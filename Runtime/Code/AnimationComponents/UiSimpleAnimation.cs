using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace GuiToolkit
{
	/// <summary>
	/// A curve-driven procedural animation (UiSimpleAnimationBase, requires a RectTransform) that tweens a target
	/// RectTransform's position, rotation, scale, alpha (via a Graphic or CanvasGroup) and skew (via a referenced
	/// UiSkew) over a normalized timeline, with the active channels chosen by a Support flag mask. It includes
	/// slide-in/out helpers and optional canvas-scaler-relative distances.
	/// </summary>
	[RequireComponent(typeof(RectTransform))]
	public class UiSimpleAnimation : UiSimpleAnimationBase
	{
		// Its so UTTERLY IDIOTIC that C# hasn't got a usable preprocessor.
		// This class would be the classic use case for a member definition macro.

		#region General Members
		[Flags]
		public enum ESupport
		{
			None			= 0,
			PositionX		= 0x00000001,
			PositionY		= 0x00000002,
			RotationZ		= 0x00000100,
			ScaleX			= 0x00001000,
			ScaleY			= 0x00002000,
			Alpha			= 0x00010000,
			Skew			= 0x00020000,
			LayoutElement	= 0x00040000,
		}

		[SerializeField]
		protected ESupport m_support;

		[SerializeField]
		protected RectTransform m_target;

		[SerializeField]
		protected bool m_markTargetForLayoutRebuild;

		[SerializeField]
		protected bool m_scaleByCanvasScaler = true;

		private CanvasScaler m_canvasScaler;

		private RectTransform m_canvasRectTransform;

		public ESupport Support
		{
			get => m_support;
			set
			{
				if (m_support == value)
					return;
				
				Stop(); 
				m_support = value;
				InitFlags();
			}
		}

		public RectTransform Target
		{
			get => m_target;
			set { Stop(); m_target = value; }
		}

		public bool MarkTargetForLayoutRebuild
		{
			get => m_markTargetForLayoutRebuild;
			set { Stop(); m_markTargetForLayoutRebuild = value; }
		}

		public CanvasScaler CanvasScaler
		{
			get
			{
				if (m_canvasScaler == null)
					m_canvasScaler = GetComponentInParent<CanvasScaler>();
				return m_canvasScaler;
			}

			set
			{
				Stop();
				m_canvasScaler = value;
			}
		}

		public RectTransform CanvasRectTransform
		{
			get
			{
				if (m_canvasScaler == null)
					m_canvasRectTransform = null;

				if (m_canvasRectTransform == null)
				{
					CanvasScaler canvasScaler = CanvasScaler;
					if (canvasScaler == null)
						return null;

					m_canvasRectTransform = (RectTransform) canvasScaler.transform;
				}

				return m_canvasRectTransform;
			}
			set
			{
				Stop(); 
				m_canvasRectTransform = value;
			}
		}

		public bool ScaleByCanvasScaler
		{
			get => m_scaleByCanvasScaler;
			set { Stop(); m_scaleByCanvasScaler = value; }
		}
		#endregion

		#region Position
		[SerializeField]
		protected float m_posXStart;
		[SerializeField]
		protected float m_posXEnd;
		[SerializeField]
		protected AnimationCurve m_posXCurve;

		[SerializeField]
		protected float m_posYStart;
		[SerializeField]
		protected float m_posYEnd;
		[SerializeField]
		protected AnimationCurve m_posYCurve;

		public float PosXStart
		{
			get => m_posXStart;
			set { Stop(); m_posXStart = value; }
		}

		public float PosXEnd
		{
			get => m_posXEnd;
			set { Stop(); m_posXEnd = value; }
		}

		public AnimationCurve PosXCurve
		{
			get => m_posXCurve;
			set { Stop(); m_posXCurve = value; }
		}

		public float PosYStart
		{
			get => m_posYStart;
			set { Stop(); m_posYStart = value; }
		}

		public float PosYEnd
		{
			get => m_posYEnd;
			set { Stop(); m_posYEnd = value; }
		}

		public AnimationCurve PosYCurve
		{
			get => m_posYCurve;
			set { Stop(); m_posYCurve = value; }
		}

		[SerializeField][Optional]
		protected RectTransform m_positionStartReference;

		/// <summary>
		/// Optional: the position animation starts where this rect is - the target's centre on the reference's centre -
		/// instead of at <see cref="PosXStart"/> / <see cref="PosYStart"/> (for the animated axes; the end stays). Measured
		/// each time the animation begins, in either direction, so a reference that moved (a button in a scrolled list) is
		/// met where it is now: a dialog grows out of the button it was opened from, and shrinks back into it. The target's
		/// start scale is taken into account (its centre, not its pivot, lands on the reference); its rotation is not.
		/// Settable at runtime, since the reference usually lives in another hierarchy. Null: the start values as set.
		/// </summary>
		public RectTransform PositionStartReference
		{
			get => m_positionStartReference;
			set
			{
				Stop();
				m_positionStartReference = value;
				m_hasReferenceStart = false;
			}
		}

		// The start measured from m_positionStartReference when the animation began, in the units of Pos X/Y Start. Not
		// written to the serialized start values: an editor preview would otherwise save it into the asset.
		private Vector2 m_referenceStart;
		private bool m_hasReferenceStart;
		#endregion

		#region Rotation
		[SerializeField]
		protected float m_rotZStart;
		[SerializeField]
		protected float m_rotZEnd;
		[SerializeField]
		protected AnimationCurve m_rotZCurve;

		public float RotZStart
		{
			get => m_rotZStart;
			set { Stop(); m_rotZStart = value; }
		}

		public float RotZEnd
		{
			get => m_rotZEnd;
			set { Stop(); m_rotZEnd = value; }
		}

		public AnimationCurve RotZCurve
		{
			get => m_rotZCurve;
			set { Stop(); m_rotZCurve = value; }
		}
		#endregion

		#region Scale

		[SerializeField]
		protected float m_scaleXStart;
		[SerializeField]
		protected float m_scaleXEnd;
		[SerializeField]
		protected AnimationCurve m_scaleXCurve;

		[SerializeField]
		protected float m_scaleYStart;
		[SerializeField]
		protected float m_scaleYEnd;
		[SerializeField]
		protected AnimationCurve m_scaleYCurve;

		[SerializeField]
		protected bool m_scaleLocked;

		public float ScaleXStart
		{
			get => m_scaleXStart;
			set { Stop(); m_scaleXStart = value; }
		}

		public float ScaleXEnd
		{
			get => m_scaleXEnd;
			set { Stop(); m_scaleXEnd = value; }
		}

		public AnimationCurve ScaleXCurve
		{
			get => m_scaleXCurve;
			set { Stop(); m_scaleXCurve = value; }
		}

		public float ScaleYStart
		{
			get => m_scaleYStart;
			set { Stop(); m_scaleYStart = value; }
		}

		public float ScaleYEnd
		{
			get => m_scaleYEnd;
			set { Stop(); m_scaleYEnd = value; }
		}

		public AnimationCurve ScaleYCurve
		{
			get => m_scaleYCurve;
			set { Stop(); m_scaleYCurve = value; }
		}

		public bool ScaleLocked
		{
			get => m_scaleLocked;
			set { Stop(); m_scaleLocked = value; }
		}
		#endregion

		#region Alpha
		[SerializeField]
		protected AnimationCurve m_alphaCurve;
		[SerializeField]
		[FormerlySerializedAs("m_alphaImage")]
		protected Graphic m_alphaGraphic;
		[SerializeField]
		protected CanvasGroup m_alphaCanvasGroup;
		[SerializeField]
		[Tooltip("If set, the raycast blocking of the alpha target is switched off while the alpha value is (near) zero, and on otherwise. " +
		         "This prevents a fully faded-out element (e.g. a blocker) from still catching input. " +
		         "Toggles Graphic.raycastTarget and/or CanvasGroup.blocksRaycasts. Only relevant for the alpha animation.")]
		protected bool m_setBlocksRaycasts = false;

		public AnimationCurve AlphaCurve
		{
			get => m_alphaCurve;
			set { Stop(); m_alphaCurve = value; }
		}

		public Graphic AlphaGraphic
		{
			get => m_alphaGraphic;
			set { Stop(); m_alphaGraphic = value; }
		}

		public CanvasGroup AlphaCanvasGroup
		{
			get => m_alphaCanvasGroup;
			set { Stop(); m_alphaCanvasGroup = value; }
		}

		public bool SetBlocksRaycasts
		{
			get => m_setBlocksRaycasts;
			set { Stop(); m_setBlocksRaycasts = value; }
		}
		#endregion

		#region Skew
		[SerializeField]
		protected UiSkew m_uiSkew;
		[SerializeField]
		protected float m_skewMinHorizontal;
		[SerializeField]
		protected float m_skewMaxHorizontal;
		[SerializeField]
		protected float m_skewMinVertical;
		[SerializeField]
		protected float m_skewMaxVertical;
		[SerializeField]
		protected AnimationCurve m_skewCurveHorizontal;
		[SerializeField]
		protected AnimationCurve m_skewCurveVertical;
		#endregion

		#region Layout Element
		// Unlike scale, the preferred size of a LayoutElement is respected by a surrounding layout group,
		// so the siblings make room (or close the gap) while it animates.
		[SerializeField]
		protected LayoutElement m_layoutElement;
		[SerializeField]
		protected bool m_animatePreferredWidth;
		[SerializeField]
		protected float m_preferredWidthStart;
		[SerializeField]
		protected float m_preferredWidthEnd;
		[SerializeField]
		protected AnimationCurve m_preferredWidthCurve;
		[SerializeField]
		protected bool m_animatePreferredHeight;
		[SerializeField]
		protected float m_preferredHeightStart;
		[SerializeField]
		protected float m_preferredHeightEnd;
		[SerializeField]
		protected AnimationCurve m_preferredHeightCurve;
		// The minimum size wins over the preferred size in a layout group: animating it grows or shrinks an element
		// whose preferred size the layout can't honour (a flexible element that the group squeezes).
		[SerializeField]
		protected bool m_animateMinWidth;
		[SerializeField]
		protected float m_minWidthStart;
		[SerializeField]
		protected float m_minWidthEnd;
		[SerializeField]
		protected AnimationCurve m_minWidthCurve;
		[SerializeField]
		protected bool m_animateMinHeight;
		[SerializeField]
		protected float m_minHeightStart;
		[SerializeField]
		protected float m_minHeightEnd;
		[SerializeField]
		protected AnimationCurve m_minHeightCurve;

		public LayoutElement LayoutElement
		{
			get => m_layoutElement;
			set { Stop(); m_layoutElement = value; }
		}

		public bool AnimatePreferredWidth
		{
			get => m_animatePreferredWidth;
			set { Stop(); m_animatePreferredWidth = value; }
		}

		public float PreferredWidthStart
		{
			get => m_preferredWidthStart;
			set { Stop(); m_preferredWidthStart = value; }
		}

		public float PreferredWidthEnd
		{
			get => m_preferredWidthEnd;
			set { Stop(); m_preferredWidthEnd = value; }
		}

		public AnimationCurve PreferredWidthCurve
		{
			get => m_preferredWidthCurve;
			set { Stop(); m_preferredWidthCurve = value; }
		}

		public bool AnimatePreferredHeight
		{
			get => m_animatePreferredHeight;
			set { Stop(); m_animatePreferredHeight = value; }
		}

		public float PreferredHeightStart
		{
			get => m_preferredHeightStart;
			set { Stop(); m_preferredHeightStart = value; }
		}

		public float PreferredHeightEnd
		{
			get => m_preferredHeightEnd;
			set { Stop(); m_preferredHeightEnd = value; }
		}

		public AnimationCurve PreferredHeightCurve
		{
			get => m_preferredHeightCurve;
			set { Stop(); m_preferredHeightCurve = value; }
		}

		public bool AnimateMinWidth
		{
			get => m_animateMinWidth;
			set { Stop(); m_animateMinWidth = value; }
		}

		public float MinWidthStart
		{
			get => m_minWidthStart;
			set { Stop(); m_minWidthStart = value; }
		}

		public float MinWidthEnd
		{
			get => m_minWidthEnd;
			set { Stop(); m_minWidthEnd = value; }
		}

		public AnimationCurve MinWidthCurve
		{
			get => m_minWidthCurve;
			set { Stop(); m_minWidthCurve = value; }
		}

		public bool AnimateMinHeight
		{
			get => m_animateMinHeight;
			set { Stop(); m_animateMinHeight = value; }
		}

		public float MinHeightStart
		{
			get => m_minHeightStart;
			set { Stop(); m_minHeightStart = value; }
		}

		public float MinHeightEnd
		{
			get => m_minHeightEnd;
			set { Stop(); m_minHeightEnd = value; }
		}

		public AnimationCurve MinHeightCurve
		{
			get => m_minHeightCurve;
			set { Stop(); m_minHeightCurve = value; }
		}
		#endregion

		// TODO: sound

		// TODO: animator

		// TODO: particles

		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animatePositionX;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animatePositionY;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animatePosition;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animateRotationZ;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animateScaleX;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animateScaleY;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animateScale;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animateAlpha;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animateSkew;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_animateLayoutElement;
		#region debug serialize member
		#if DEBUG_SIMPLE_ANIMATION
			[SerializeField]
		#endif
		#endregion
		private bool m_flagsSet;


		public void SetSlideX( RectTransform _rectTransform, bool _in, bool _left)
		{
			Log($"SetSlideX({_rectTransform.gameObject.name}, {_in}, {_left})");
			Stop();
			float width = _rectTransform.rect.width / xRatio;

			if (_in)
			{
				m_posXEnd = 0;
				m_posXStart = _left ? -width : width;
			}
			else
			{
				m_posXStart = 0;
				m_posXEnd = _left ? -width : width;
			}
		}

		public void SetSlideY( RectTransform _rectTransform, bool _in, bool _up)
		{
			Log($"SetSlideY({_rectTransform.gameObject.name}, {_in}, {_up})");
			Stop();
			float height = _rectTransform.rect.height / yRatio;

			if (_in)
			{
				m_posYEnd = 0;
				m_posYStart = _up ? -height : height;
			}
			else
			{
				m_posYStart = 0;
				m_posYEnd = _up ? -height : height;
			}
		}

		private float xRatio
		{
			get
			{
				if (!m_scaleByCanvasScaler || CanvasRectTransform == null)
					return 1;

				return CanvasRectTransform.sizeDelta.x / CanvasScaler.referenceResolution.x;
			}
		}

		private float yRatio
		{
			get
			{
				if (!m_scaleByCanvasScaler || CanvasRectTransform == null)
					return 1;

				return CanvasRectTransform.sizeDelta.y / CanvasScaler.referenceResolution.y;
			}
		}

		private void InitFlags()
		{
			// HasFlags() creates GC allocs, so we cache it here (OnAnimate(), where it is used, is called quite often)
			m_animatePositionX = m_support.HasFlags(ESupport.PositionX);
			m_animatePositionY = m_support.HasFlags(ESupport.PositionY);
			m_animatePosition = m_animatePositionX || m_animatePositionY;
			m_animateRotationZ = m_support.HasFlags(ESupport.RotationZ);
			m_animateScaleX = m_support.HasFlags(ESupport.ScaleX);
			m_animateScaleY = m_support.HasFlags(ESupport.ScaleY);
			m_animateScale = m_animateScaleX || m_animateScaleY;
			m_animateAlpha = m_support.HasFlags(ESupport.Alpha);
			m_animateSkew = m_support.HasFlags(ESupport.Skew);
			m_animateLayoutElement = m_support.HasFlags(ESupport.LayoutElement);
			m_flagsSet = true;
			Log( "InitFlags() done: "
				+ $"m_animatePositionX: {m_animatePositionX}, "
				+ $"m_animatePositionY: {m_animatePositionY}, "
				+ $"m_animatePosition: {m_animatePosition}, "
				+ $"m_animateRotationZ: {m_animateRotationZ}, "
				+ $"m_animateScaleX: {m_animateScaleX}, "
				+ $"m_animateScaleY: {m_animateScaleY}, "
				+ $"m_animateScale: {m_animateScale}, "
				+ $"m_animateAlpha: {m_animateAlpha}, "
				+ $"m_animateSkew: {m_animateSkew}, "
				+ $"m_animateLayoutElement: {m_animateLayoutElement}, "
				+ $"m_flagsSet: {m_flagsSet}"
			);
		}

		private void ClearFlags()
		{
			Log("ClearFlags()");
			m_support = ESupport.None;
			m_animatePositionX = false;
			m_animatePositionY = false;
			m_animatePosition = false;
			m_animateRotationZ = false;
			m_animateScaleX = false;
			m_animateScaleY = false;
			m_animateScale = false;
			m_animateAlpha = false;
			m_animateSkew = false;
			m_animateLayoutElement = false;
			m_flagsSet = false;
		}

		protected override void Awake()
		{
			base.Awake();
			if (m_canvasScaler == null && m_scaleByCanvasScaler)
				m_canvasScaler = GetComponentInParent<CanvasScaler>();

			InitFlags();
		}

#if false
		public void SetStackAnimationType( EStackAnimationType _stackAnimationType, bool _backwards, AnimationCurve _animationCurve )
		{
			if (_stackAnimationType == EStackAnimationType.None)
				return;

			if (CanvasScaler == null)
			{
				UiLog.LogError("Can not perform stack animation without canvas scaler!");
				return;
			}

			Log($"SetStackAnimationType({_stackAnimationType}, {_backwards}, {_animationCurve} )");

			if (_backwards)
			{
				switch(_stackAnimationType)
				{
					default:
					case EStackAnimationType.None:
						Debug.Assert(false);
						break;
					case EStackAnimationType.LeftToRight:
						_stackAnimationType = EStackAnimationType.RightToLeft;
						break;
					case EStackAnimationType.RightToLeft:
						_stackAnimationType = EStackAnimationType.LeftToRight;
						break;
					case EStackAnimationType.TopToBottom:
						_stackAnimationType = EStackAnimationType.BottomToTop;
						break;
					case EStackAnimationType.BottomToTop:
						_stackAnimationType = EStackAnimationType.TopToBottom;
						break;
				}
			}

			ClearFlags();
			m_scaleByCanvasScaler = true;
			m_animatePosition = true;

			Vector2 res = CanvasScaler.referenceResolution;
			switch (_stackAnimationType)
			{
				default:
				case EStackAnimationType.None:
					Debug.Assert(false);
					break;
				case EStackAnimationType.LeftToRight:
					CheckCurve(false, _animationCurve);
					m_support = ESupport.PositionX;
					m_animatePositionX = true;
					m_posXStart = res.x;
					m_posXEnd = 0;
					break;
				case EStackAnimationType.RightToLeft:
					CheckCurve(false, _animationCurve);
					m_support = ESupport.PositionX;
					m_animatePositionX = true;
					m_posXStart = -res.x;
					m_posXEnd = 0;
					break;
				case EStackAnimationType.TopToBottom:
					CheckCurve(true, _animationCurve);
					m_support = ESupport.PositionY;
					m_animatePositionY = true;
					m_posYStart = -res.y;
					m_posYEnd = 0;
					break;
				case EStackAnimationType.BottomToTop:
					CheckCurve(true, _animationCurve);
					m_support = ESupport.PositionY;
					m_animatePositionY = true;
					m_posYStart = res.y;
					m_posYEnd = 0;
					break;
			}
			m_flagsSet = true;
		}
#endif

#if UNITY_EDITOR
		// In editor, while not play mode, we have no Awake, so we set the flags when initializing the animation
		protected override void OnInitAnimate()
		{
			if (!Application.isPlaying)
				InitFlags();
		}
#endif

		protected override void OnBeginAnimate()
		{
			base.OnBeginAnimate();
			UpdateReferenceStart();
		}

		// Where the target has to start for its centre to be on the reference's centre, in its anchored position (divided by
		// the canvas scaler ratio AnimatePosition multiplies with). Done in the target's parent space: the reference may be
		// anywhere, even on another canvas.
		private void UpdateReferenceStart()
		{
			m_hasReferenceStart = false;
			if (m_positionStartReference == null || m_target == null)
				return;

			if (!m_flagsSet)
				InitFlags();

			var parent = m_target.parent as RectTransform;
			if (!m_animatePosition || parent == null)
				return;

			Vector2 referenceCentre = parent.InverseTransformPoint(m_positionStartReference.TransformPoint(m_positionStartReference.rect.center));
			// what the anchored position leaves out of the local position: the anchors' reference point, fixed while the
			// parent's size and the anchors stay
			Vector2 anchoredToLocal = (Vector2)m_target.localPosition - m_target.anchoredPosition;
			// the rect's centre from its pivot, at the scale the animation starts with
			Vector2 centreFromPivot = Vector2.Scale(m_target.rect.center, StartScale());
			Vector2 start = referenceCentre - anchoredToLocal - centreFromPivot;

			m_referenceStart = new Vector2(start.x / xRatio, start.y / yRatio);
			m_hasReferenceStart = true;
			Log($"UpdateReferenceStart() reference:{m_positionStartReference.gameObject.name}, start:{m_referenceStart}");
		}

		// The target's scale at the beginning of the animation (normalized time 0), as AnimateScale sets it.
		private Vector2 StartScale()
		{
			Vector2 scale = m_target.localScale;
			if (!m_animateScale)
				return scale;

			if ((m_scaleLocked || m_animateScaleX) && m_scaleXCurve != null)
				scale.x = Mathf.LerpUnclamped(m_scaleXStart, m_scaleXEnd, m_scaleXCurve.Evaluate(0));

			if (m_scaleLocked)
				scale.y = scale.x;
			else if (m_animateScaleY && m_scaleYCurve != null)
				scale.y = Mathf.LerpUnclamped(m_scaleYStart, m_scaleYEnd, m_scaleYCurve.Evaluate(0));

			return scale;
		}

		protected override void OnAnimate(float _normalizedTime)
		{
			Log($"OnAnimate({_normalizedTime}) m_support:{m_support} m_flagsSet: {m_flagsSet} m_target.gameObject:{(m_target == null ? "null" : m_target.gameObject.name) }");
			
			if (!m_flagsSet)
				InitFlags();

			// Writing to a target Unity has already destroyed is not the harmless no-op it looks like.
			// The write reaches SetLocalRotation with a transform hierarchy whose job fence is gone, and
			// that synchronisation faults inside the engine - a hard crash, not an exception one could
			// catch. Seen on Nintendo Switch in the two-player character selection, where a panel is torn
			// down while its animation is still running.
			//
			// Only the three animators that touch the target are skipped. Alpha and skew hold their own
			// references and are the whole point of a component that animates a fade with no target set,
			// so they keep running.
			bool hasTarget = m_target != null;

			if( m_animatePosition && hasTarget )
				AnimatePosition(_normalizedTime);

			if ( m_animateRotationZ && hasTarget )
				AnimateRotation(_normalizedTime);

			if ( m_animateScale && hasTarget )
				AnimateScale(_normalizedTime);

			if ( m_animateAlpha )
				AnimateAlpha(_normalizedTime);

			if (m_animateSkew)
				AnimateSkew(_normalizedTime);

			if (m_animateLayoutElement)
				AnimateLayoutElement(_normalizedTime);

			if (m_markTargetForLayoutRebuild && hasTarget)
				LayoutRebuilder.MarkLayoutForRebuild(m_target);
		}

		private void AnimateSkew(float _normalizedTime)
		{
			bool animateX = m_skewCurveHorizontal != null && m_skewCurveHorizontal.length > 1;
			bool animateY = m_skewCurveVertical != null && m_skewCurveVertical.length > 1;
			var x = animateX ? Mathf.LerpUnclamped(m_skewMinHorizontal, m_skewMaxHorizontal, m_skewCurveHorizontal.Evaluate(_normalizedTime)) : 0;
			var y = animateY ? Mathf.LerpUnclamped(m_skewMinVertical, m_skewMaxVertical, m_skewCurveVertical.Evaluate(_normalizedTime)) : 0;
			
			if (animateX && animateY)
			{
				m_uiSkew.Angles = new Vector2(x, y);
				return;
			}
			
			if (animateX)
			{
				m_uiSkew.AngleHorizontal = x;
				return;
			}
			
			if (animateY)
				m_uiSkew.AngleVertical = y;
		}

		// Holds its own reference like alpha and skew, so it runs without a target. Setting the preferred or minimum
		// size marks the layout dirty by itself.
		private void AnimateLayoutElement( float _normalizedTime )
		{
			if (m_layoutElement == null)
				return;

			if (m_animatePreferredWidth && m_preferredWidthCurve != null)
				m_layoutElement.preferredWidth = Mathf.LerpUnclamped(m_preferredWidthStart, m_preferredWidthEnd, m_preferredWidthCurve.Evaluate(_normalizedTime));

			if (m_animatePreferredHeight && m_preferredHeightCurve != null)
				m_layoutElement.preferredHeight = Mathf.LerpUnclamped(m_preferredHeightStart, m_preferredHeightEnd, m_preferredHeightCurve.Evaluate(_normalizedTime));

			if (m_animateMinWidth && m_minWidthCurve != null)
				m_layoutElement.minWidth = Mathf.LerpUnclamped(m_minWidthStart, m_minWidthEnd, m_minWidthCurve.Evaluate(_normalizedTime));

			if (m_animateMinHeight && m_minHeightCurve != null)
				m_layoutElement.minHeight = Mathf.LerpUnclamped(m_minHeightStart, m_minHeightEnd, m_minHeightCurve.Evaluate(_normalizedTime));

			Log($"AnimateLayoutElement({_normalizedTime}), preferred:{m_layoutElement.preferredWidth}x{m_layoutElement.preferredHeight}, min:{m_layoutElement.minWidth}x{m_layoutElement.minHeight}");

#if UNITY_EDITOR
			// The new size only marks the layout dirty; it is rebuilt when a canvas renders, which outside play mode
			// nothing triggers. Without this, the editor preview of the animation shows no movement at all.
			if (!Application.isPlaying)
			{
				Canvas.ForceUpdateCanvases();
				UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
			}
#endif
		}

		private void AnimatePosition( float _normalizedTime )
		{
			Vector2 pos = m_target.anchoredPosition;

			// animated without a beginning (Set On Start): measured now
			if (!m_hasReferenceStart && m_positionStartReference != null)
				UpdateReferenceStart();

			float startX = m_hasReferenceStart ? m_referenceStart.x : m_posXStart;
			float startY = m_hasReferenceStart ? m_referenceStart.y : m_posYStart;

			if (m_animatePositionX)
				pos.x = Mathf.LerpUnclamped(startX, m_posXEnd, m_posXCurve.Evaluate(_normalizedTime)) * xRatio;

			if (m_animatePositionY)
				pos.y = Mathf.LerpUnclamped(startY, m_posYEnd, m_posYCurve.Evaluate(_normalizedTime)) * yRatio;

			Log($"AnimatePosition({_normalizedTime}), pos:{pos}");
			m_target.anchoredPosition = pos;
		}

		private void AnimateRotation( float _normalizedTime )
		{
			Quaternion rot = m_target.localRotation;
			Vector3 angles = rot.eulerAngles;
			angles.z = Mathf.LerpUnclamped(m_rotZStart, m_rotZEnd, m_rotZCurve.Evaluate(_normalizedTime));
			Log($"AnimateRotation({_normalizedTime}), angles.z:{angles.z}");
			rot.eulerAngles = angles;
			m_target.localRotation = rot;
		}

		private void AnimateScale( float _normalizedTime )
		{
			Vector3 scale = m_target.localScale;

			if (m_scaleLocked || m_animateScaleX)
				scale.x = Mathf.LerpUnclamped(m_scaleXStart, m_scaleXEnd, m_scaleXCurve.Evaluate(_normalizedTime));

			if (m_scaleLocked)
				scale.y = scale.x;
			else if (m_animateScaleY)
				scale.y = Mathf.LerpUnclamped(m_scaleYStart, m_scaleYEnd, m_scaleYCurve.Evaluate(_normalizedTime));

			Log($"AnimateScale({_normalizedTime}), scale:{scale}");

			m_target.localScale = scale;
		}

		private void AnimateAlpha( float _normalizedTime )
		{
			float alpha = m_alphaCurve.Evaluate(_normalizedTime);

			Log($"AnimateAlpha({_normalizedTime}), alpha:{alpha}");

			// When m_setBlocksRaycasts is set, an (near) invisible target must no longer block/catch input.
			bool visible = !Mathf.Approximately(0, alpha);

			if (m_alphaGraphic != null)
			{
				Color c = m_alphaGraphic.color;
				c.a = alpha;
				m_alphaGraphic.color = c;

				if (m_setBlocksRaycasts)
					m_alphaGraphic.raycastTarget = visible;
			}

			if (m_alphaCanvasGroup != null)
			{
				m_alphaCanvasGroup.interactable = visible;
				m_alphaCanvasGroup.alpha = alpha;

				if (m_setBlocksRaycasts)
					m_alphaCanvasGroup.blocksRaycasts = visible;
			}
		}

	}
}
