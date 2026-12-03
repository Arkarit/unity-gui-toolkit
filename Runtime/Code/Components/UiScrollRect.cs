using DigitalRuby.Tween;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GuiToolkit
{
	/// <summary>
	/// A UiThing that sits next to a Unity ScrollRect on the same GameObject (added via RequireComponent) and adds
	/// convenience behavior: EnsureChildVisibility scrolls (optionally tweened, with neighbor padding) so a given
	/// child comes into view, plus an optional initial normalized scroll position applied on enable.
	/// </summary>
	[RequireComponent(typeof(ScrollRect))]
	public class UiScrollRect : UiThing
	{
		[SerializeField] protected bool m_useInitialNormalizedPosition;
		[SerializeField] protected Vector2 m_initialNormalizedPosition = new Vector2(0,1);

		[Tooltip("Duration of tween to make child visible. 0 means instant.")]
		[SerializeField] protected float m_ensureChildVisibilityDuration = 0.3f;

		[Tooltip("Padding (Fraction of child width). If a child isn't the first or the last child, it makes sense to also display the neighbor tabs. This distance is used for that.")]
		[SerializeField] protected float m_ensureChildVisibilityPadding = 0.4f;

		private ScrollRect m_scrollRect;
		private Vector3Tween m_ensureChildVisibilityTween = null;

		protected bool IsEnsureChildVisibilityAnimated => !Mathf.Approximately(m_ensureChildVisibilityDuration, 0);

		public ScrollRect ScrollRect
		{
			get
			{
				if (m_scrollRect == null)
					m_scrollRect = GetComponent<ScrollRect>();
				return m_scrollRect;
			}
		}

		/// <summary>
		/// Scrolls so that _child is fully visible in the viewport (with the neighbor padding unless it is the first or
		/// last child), tweened unless _forceInstant or the duration is 0.
		///
		/// Works in the content's own local space and moves only the scroll axis of its anchoredPosition. It used to
		/// tween the content's world position, start and end captured at the call: while the scroll view itself moved
		/// (a panel's show animation sliding it in), the tween kept writing the old world position, and the content
		/// ended up displaced by however far the panel had moved - on the axis that does not even scroll.
		/// </summary>
		public void EnsureChildVisibility( RectTransform _child, bool _forceInstant = false )
		{
			if (m_ensureChildVisibilityTween != null)
			{
				TweenFactory.RemoveTween(m_ensureChildVisibilityTween, TweenStopBehavior.Complete);
				m_ensureChildVisibilityTween = null;
			}

			var content = ScrollRect.content;
			var space = content != null ? content.parent as RectTransform : null;
			if (space == null || _child == null)
				return;

			var viewport = ScrollRect.viewport != null ? ScrollRect.viewport : (RectTransform)ScrollRect.transform;

			float padding = m_ensureChildVisibilityPadding;
			int siblingIndex = _child.GetSiblingIndex();

			if (siblingIndex == 0 || siblingIndex == content.childCount - 1)
				padding = 0;

			// Both in the space the content's anchoredPosition lives in, so a distance there is a distance to move it by.
			Rect viewportRect = RectIn(viewport, space);
			Rect childRect = RectIn(_child, space);

			bool horizontal = ScrollRect.horizontal;
			float val = horizontal
				? GetScrollValue(viewportRect.x, viewportRect.width, childRect.x, childRect.width)
				: GetScrollValue(viewportRect.y, viewportRect.height, childRect.y, childRect.height);
			if (Mathf.Approximately(val, 0))
				return;

			val += padding * (horizontal ? childRect.width : childRect.height) * Mathf.Sign(val);

			float start = horizontal ? content.anchoredPosition.x : content.anchoredPosition.y;
			float end = start + val;

			if (_forceInstant || !IsEnsureChildVisibilityAnimated)
			{
				SetScrollAxis(horizontal, end);
				return;
			}

			System.Action<ITween<Vector3>> updateBar = ( t ) => SetScrollAxis(horizontal, t.CurrentValue.x);

			m_ensureChildVisibilityTween = gameObject.Tween("makeVisible", new Vector3(start, 0, 0), new Vector3(end, 0, 0),
				m_ensureChildVisibilityDuration, TweenScaleFunctions.QuadraticEaseInOut, updateBar);
		}

		// Moves the content along the scroll axis only; the other axis stays where its layout put it.
		private void SetScrollAxis( bool _horizontal, float _value )
		{
			var content = ScrollRect.content;
			if (content == null)
				return;

			var pos = content.anchoredPosition;
			if (_horizontal)
				pos.x = _value;
			else
				pos.y = _value;
			content.anchoredPosition = pos;
		}

		private static readonly Vector3[] s_corners = new Vector3[4];

		// _rect's bounds in _space's local coordinates.
		private static Rect RectIn( RectTransform _rect, RectTransform _space )
		{
			_rect.GetWorldCorners(s_corners);
			Vector2 min = _space.InverseTransformPoint(s_corners[0]);
			Vector2 max = min;
			for (int i = 1; i < 4; i++)
			{
				Vector2 p = _space.InverseTransformPoint(s_corners[i]);
				min = Vector2.Min(min, p);
				max = Vector2.Max(max, p);
			}
			return new Rect(min, max - min);
		}

		private float GetScrollValue(float _xViewport, float _wViewport, float _xChild, float _wChild)
		{
			if (_xChild < _xViewport)
				return _xViewport - _xChild;

			if (_xChild + _wChild > _xViewport + _wViewport)
				return (_xViewport + _wViewport) - (_xChild + _wChild);

			return 0;
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (m_useInitialNormalizedPosition)
				StartCoroutine(DelayedScrollToTop());
		}

		protected IEnumerator DelayedScrollToTop()
		{
			yield return 0;
			ScrollRect.normalizedPosition = m_initialNormalizedPosition;
		}
	}
}