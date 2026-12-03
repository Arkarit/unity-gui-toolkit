using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GuiToolkit.Test
{
	/// <summary>
	/// Tests for <see cref="UiSimpleAnimation.PositionStartReference"/>: the movement starts where another rect is, so a dialog
	/// can grow out of the button it was opened from.
	///
	/// Everything is checked in world space, the way it ends up on screen: at the beginning (Reset to 0) the target's centre
	/// sits on the reference's centre, at the end (Reset to 1) the target is where End puts it. The reference lives in another,
	/// scaled hierarchy on purpose, as a button in a scrolled strip does.
	/// </summary>
	[EditorAware]
	public class TestUiSimpleAnimationStartReference
	{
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
		public void AtTheBeginning_TheTargetsCentreIsOnTheReference()
		{
			var (animation, target, reference) = Create(new Vector2(0.5f, 0.5f));

			animation.Reset(false);

			AssertSameCentre(target, reference);
		}

		[Test]
		public void AtTheEnd_TheTargetIsWhereEndPutsIt()
		{
			var (animation, target, _) = Create(new Vector2(0.5f, 0.5f));

			animation.Reset(true);

			Assert.AreEqual(Vector2.zero, target.anchoredPosition);
		}

		[Test]
		public void WithAStartScaleAndAPivotInTheCorner_TheCentreStillLandsOnTheReference()
		{
			var (animation, target, reference) = Create(Vector2.zero);
			animation.Support |= UiSimpleAnimation.ESupport.ScaleX | UiSimpleAnimation.ESupport.ScaleY;
			animation.ScaleXStart = 0.25f;
			animation.ScaleXEnd = 1f;
			animation.ScaleXCurve = AnimationCurve.Linear(0, 0, 1, 1);
			animation.ScaleYStart = 0.25f;
			animation.ScaleYEnd = 1f;
			animation.ScaleYCurve = AnimationCurve.Linear(0, 0, 1, 1);

			animation.Reset(false);

			Assert.AreEqual(0.25f, target.localScale.x, 0.001f);
			AssertSameCentre(target, reference);
		}

		[Test]
		public void AReferenceThatMoved_IsMetWhereItIsNow()
		{
			var (animation, target, reference) = Create(new Vector2(0.5f, 0.5f));
			animation.Reset(false);

			reference.anchoredPosition += new Vector2(120f, -80f);
			animation.Reset(false);

			AssertSameCentre(target, reference);
		}

		[Test]
		public void WithoutAReference_TheStartValuesCount()
		{
			var (animation, target, _) = Create(new Vector2(0.5f, 0.5f));
			animation.PositionStartReference = null;

			animation.Reset(false);

			Assert.AreEqual(new Vector2(-300f, 200f), target.anchoredPosition);
		}

		[Test]
		public void OnlyXAnimated_YStaysWhereItIs()
		{
			var (animation, target, reference) = Create(new Vector2(0.5f, 0.5f));
			animation.Support = UiSimpleAnimation.ESupport.PositionX;
			target.anchoredPosition = new Vector2(0, 33f);

			animation.Reset(false);

			Assert.AreEqual(33f, target.anchoredPosition.y, 0.001f);
			Assert.AreEqual(WorldCentre(reference).x, WorldCentre(target).x, 0.01f);
		}

		// A target (the dialog) and a reference (the button) on one canvas, the reference under a parent of its own that is
		// moved and scaled. The animation moves the target from Start (-300, 200) to End (0, 0), linearly.
		private (UiSimpleAnimation animation, RectTransform target, RectTransform reference) Create( Vector2 _targetPivot )
		{
			var canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
			m_created.Add(canvas);
			((RectTransform)canvas.transform).sizeDelta = new Vector2(1600, 900);

			var holder = NewRect("Holder", canvas.transform);
			holder.anchoredPosition = new Vector2(-500f, -250f);
			holder.localScale = new Vector3(2f, 2f, 1f);
			var reference = NewRect("Reference", holder);
			reference.sizeDelta = new Vector2(120f, 60f);
			reference.anchoredPosition = new Vector2(30f, 10f);

			var target = NewRect("Target", canvas.transform);
			target.anchorMin = target.anchorMax = new Vector2(0.2f, 0.8f);
			target.pivot = _targetPivot;
			target.sizeDelta = new Vector2(600f, 400f);

			var animation = target.gameObject.AddComponent<UiSimpleAnimation>();
			animation.ScaleByCanvasScaler = false;
			animation.Target = target;
			animation.Support = UiSimpleAnimation.ESupport.PositionX | UiSimpleAnimation.ESupport.PositionY;
			animation.PosXStart = -300f;
			animation.PosXEnd = 0f;
			animation.PosXCurve = AnimationCurve.Linear(0, 0, 1, 1);
			animation.PosYStart = 200f;
			animation.PosYEnd = 0f;
			animation.PosYCurve = AnimationCurve.Linear(0, 0, 1, 1);
			animation.PositionStartReference = reference;
			return (animation, target, reference);
		}

		private static RectTransform NewRect( string _name, Transform _parent )
		{
			var go = new GameObject(_name, typeof(RectTransform));
			go.transform.SetParent(_parent, false);
			return (RectTransform)go.transform;
		}

		private static Vector2 WorldCentre( RectTransform _rect ) => _rect.TransformPoint(_rect.rect.center);

		private static void AssertSameCentre( RectTransform _target, RectTransform _reference )
		{
			var target = WorldCentre(_target);
			var reference = WorldCentre(_reference);
			Assert.AreEqual(reference.x, target.x, 0.01f, "x");
			Assert.AreEqual(reference.y, target.y, 0.01f, "y");
		}
	}
}
