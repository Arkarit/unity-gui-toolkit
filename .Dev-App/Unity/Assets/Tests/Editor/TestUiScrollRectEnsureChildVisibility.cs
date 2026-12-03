using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GuiToolkit.Test
{
	/// <summary>
	/// Tests for <see cref="UiScrollRect.EnsureChildVisibility"/>: a child out of sight scrolls into the viewport, along the
	/// scroll axis only.
	///
	/// The case that broke: the tween wrote the content's world position, captured when it started. A scroll view that
	/// moved meanwhile (a panel sliding in) got its content pushed off by that distance - also on the axis that does not
	/// scroll. Moving the whole scroll view between the calls stands in for that here: in local terms nothing changes.
	/// Only the instant path is tested; the tween goes through the same axis setter.
	/// </summary>
	[EditorAware]
	public class TestUiScrollRectEnsureChildVisibility
	{
		private const float ViewportWidth = 300f;
		private const float ViewportHeight = 100f;
		private const float ChildSize = 200f;

		private readonly List<Object> m_created = new();

		[TearDown]
		public void TearDown()
		{
			foreach (var obj in m_created)
			{
				if (obj != null)
					Object.DestroyImmediate(obj);
			}

			m_created.Clear();
		}

		[Test]
		public void Horizontal_AChildBeyondTheRightEdge_ScrollsIntoView()
		{
			var (scroll, children) = Create(true, 4);

			scroll.EnsureChildVisibility(children[3], true);

			AssertInside(scroll, children[3], true);
		}

		[Test]
		public void Horizontal_TheOtherAxisStays_AlsoWhenTheScrollViewMoved()
		{
			var (scroll, children) = Create(true, 4);
			var content = scroll.ScrollRect.content;
			float y = content.anchoredPosition.y;

			// the scroll view slides, as in a panel's show animation
			scroll.transform.position += new Vector3(0, -250f, 0);
			scroll.EnsureChildVisibility(children[2], true);

			Assert.AreEqual(y, content.anchoredPosition.y, 0.01f);
			AssertInside(scroll, children[2], true);
		}

		[Test]
		public void Horizontal_AChildLeftOfTheView_ScrollsBack()
		{
			var (scroll, children) = Create(true, 4);
			scroll.EnsureChildVisibility(children[3], true);

			scroll.EnsureChildVisibility(children[0], true);

			AssertInside(scroll, children[0], true);
		}

		[Test]
		public void Vertical_AChildBelowTheView_ScrollsUpIntoIt()
		{
			var (scroll, children) = Create(false, 4);
			var content = scroll.ScrollRect.content;
			float x = content.anchoredPosition.x;

			scroll.EnsureChildVisibility(children[3], true);

			AssertInside(scroll, children[3], false);
			Assert.AreEqual(x, content.anchoredPosition.x, 0.01f);
		}

		[Test]
		public void AVisibleChild_MovesNothing()
		{
			var (scroll, children) = Create(true, 4);
			var before = scroll.ScrollRect.content.anchoredPosition;

			scroll.EnsureChildVisibility(children[0], true);

			Assert.AreEqual(before, scroll.ScrollRect.content.anchoredPosition);
		}

		// A scroll view with a viewport and a content holding _count children in a row (or a column), placed by hand: the
		// test needs no layout pass. The viewport is narrower than one child plus a bit, so most are out of sight.
		private (UiScrollRect scroll, List<RectTransform> children) Create( bool _horizontal, int _count )
		{
			var canvas = new GameObject("Canvas", typeof(Canvas));
			m_created.Add(canvas);

			var root = new GameObject("Scroll", typeof(RectTransform));
			root.transform.SetParent(canvas.transform, false);
			var rootRect = (RectTransform)root.transform;
			rootRect.sizeDelta = new Vector2(ViewportWidth, ViewportHeight);

			var viewport = new GameObject("Viewport", typeof(RectTransform));
			viewport.transform.SetParent(root.transform, false);
			var viewportRect = (RectTransform)viewport.transform;
			viewportRect.anchorMin = Vector2.zero;
			viewportRect.anchorMax = Vector2.one;
			viewportRect.sizeDelta = Vector2.zero;

			var content = new GameObject("Content", typeof(RectTransform));
			content.transform.SetParent(viewport.transform, false);
			var contentRect = (RectTransform)content.transform;
			contentRect.anchorMin = contentRect.anchorMax = new Vector2(0, 1);
			contentRect.pivot = new Vector2(0, 1);
			contentRect.anchoredPosition = Vector2.zero;
			contentRect.sizeDelta = _horizontal ? new Vector2(ChildSize * _count, ViewportHeight) : new Vector2(ViewportWidth, ChildSize * _count);

			var children = new List<RectTransform>();
			for (int i = 0; i < _count; i++)
			{
				var child = new GameObject("Child " + i, typeof(RectTransform));
				child.transform.SetParent(content.transform, false);
				var rect = (RectTransform)child.transform;
				rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
				rect.pivot = new Vector2(0, 1);
				rect.sizeDelta = _horizontal ? new Vector2(ChildSize, ViewportHeight) : new Vector2(ViewportWidth, ChildSize);
				rect.anchoredPosition = _horizontal ? new Vector2(i * ChildSize, 0) : new Vector2(0, -i * ChildSize);
				children.Add(rect);
			}

			var scrollRect = root.AddComponent<ScrollRect>();
			scrollRect.viewport = viewportRect;
			scrollRect.content = contentRect;
			scrollRect.horizontal = _horizontal;
			scrollRect.vertical = !_horizontal;

			var scroll = root.AddComponent<UiScrollRect>();
			return (scroll, children);
		}

		// Along the scroll axis the child lies within the viewport (a child larger than the view along it at least
		// reaches across it).
		private static void AssertInside( UiScrollRect _scroll, RectTransform _child, bool _horizontal )
		{
			var view = WorldRect(_scroll.ScrollRect.viewport);
			var child = WorldRect(_child);
			if (_horizontal)
			{
				Assert.GreaterOrEqual(child.xMin, view.xMin - 0.01f, "left edge");
				Assert.LessOrEqual(child.xMax, view.xMax + 0.01f + Mathf.Max(0, child.width - view.width), "right edge");
			}
			else
			{
				Assert.LessOrEqual(child.yMax, view.yMax + 0.01f + Mathf.Max(0, child.height - view.height), "top edge");
				Assert.GreaterOrEqual(child.yMin, view.yMin - 0.01f - Mathf.Max(0, child.height - view.height), "bottom edge");
			}
		}

		private static readonly Vector3[] s_corners = new Vector3[4];

		private static Rect WorldRect( RectTransform _rect )
		{
			_rect.GetWorldCorners(s_corners);
			return Rect.MinMaxRect(s_corners[0].x, s_corners[0].y, s_corners[2].x, s_corners[2].y);
		}
	}
}
