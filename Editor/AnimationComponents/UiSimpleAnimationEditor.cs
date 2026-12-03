using UnityEditor;
using UnityEngine;

namespace GuiToolkit.Editor
{
	[CustomEditor(typeof(UiSimpleAnimation), true)]
	public class UiSimpleAnimationEditor : UiSimpleAnimationBaseEditor
	{
		protected SerializedProperty m_supportProp;
		protected SerializedProperty m_targetProp;
		protected SerializedProperty m_markTargetForLayoutRebuildProp;
		protected SerializedProperty m_canvasScalerProp;
		protected SerializedProperty m_canvasRectTransformProp;
		protected SerializedProperty m_scaleByCanvasScalerProp;
		protected SerializedProperty m_posXStartProp;
		protected SerializedProperty m_posXEndProp;
		protected SerializedProperty m_posXCurveProp;
		protected SerializedProperty m_posYStartProp;
		protected SerializedProperty m_posYEndProp;
		protected SerializedProperty m_posYCurveProp;
		protected SerializedProperty m_positionStartReferenceProp;
		protected SerializedProperty m_rotZStartProp;
		protected SerializedProperty m_rotZEndProp;
		protected SerializedProperty m_rotZCurveProp;
		protected SerializedProperty m_scaleXStartProp;
		protected SerializedProperty m_scaleXEndProp;
		protected SerializedProperty m_scaleXCurveProp;
		protected SerializedProperty m_scaleYStartProp;
		protected SerializedProperty m_scaleYEndProp;
		protected SerializedProperty m_scaleYCurveProp;
		protected SerializedProperty m_scaleLockedProp;
		protected SerializedProperty m_alphaCurveProp;
		protected SerializedProperty m_alphaGraphicProp;
		protected SerializedProperty m_alphaCanvasGroupProp;
		protected SerializedProperty m_setBlocksRaycastsProp;
		protected SerializedProperty m_uiSkewProp;
		protected SerializedProperty m_skewMinHorizontalProp;
		protected SerializedProperty m_skewMaxHorizontalProp;
		protected SerializedProperty m_skewMinVerticalProp;
		protected SerializedProperty m_skewMaxVerticalProp;
		protected SerializedProperty m_skewCurveHorizontalProp;
		protected SerializedProperty m_skewCurveVerticalProp;
		protected SerializedProperty m_layoutElementProp;
		protected SerializedProperty m_animatePreferredWidthProp;
		protected SerializedProperty m_preferredWidthStartProp;
		protected SerializedProperty m_preferredWidthEndProp;
		protected SerializedProperty m_preferredWidthCurveProp;
		protected SerializedProperty m_animatePreferredHeightProp;
		protected SerializedProperty m_preferredHeightStartProp;
		protected SerializedProperty m_preferredHeightEndProp;
		protected SerializedProperty m_preferredHeightCurveProp;
		protected SerializedProperty m_animateMinWidthProp;
		protected SerializedProperty m_minWidthStartProp;
		protected SerializedProperty m_minWidthEndProp;
		protected SerializedProperty m_minWidthCurveProp;
		protected SerializedProperty m_animateMinHeightProp;
		protected SerializedProperty m_minHeightStartProp;
		protected SerializedProperty m_minHeightEndProp;
		protected SerializedProperty m_minHeightCurveProp;


		protected SerializedProperty m_optionalMouseOverSlaveAnimationResetProp;
		
		protected SerializedProperty m_optionalMouseOverSlaveAnimationProp;

		public override void OnEnable()
		{
			base.OnEnable();

			m_supportProp = serializedObject.FindProperty("m_support");
			m_targetProp = serializedObject.FindProperty("m_target");
			m_markTargetForLayoutRebuildProp = serializedObject.FindProperty("m_markTargetForLayoutRebuild");
			m_canvasScalerProp = serializedObject.FindProperty("m_canvasScaler");
			m_canvasRectTransformProp = serializedObject.FindProperty("m_canvasRectTransform");
			m_scaleByCanvasScalerProp = serializedObject.FindProperty("m_scaleByCanvasScaler");
			m_posXStartProp = serializedObject.FindProperty("m_posXStart");
			m_posXEndProp = serializedObject.FindProperty("m_posXEnd");
			m_posXCurveProp = serializedObject.FindProperty("m_posXCurve");
			m_posYStartProp = serializedObject.FindProperty("m_posYStart");
			m_posYEndProp = serializedObject.FindProperty("m_posYEnd");
			m_posYCurveProp = serializedObject.FindProperty("m_posYCurve");
			m_positionStartReferenceProp = serializedObject.FindProperty("m_positionStartReference");
			m_rotZStartProp = serializedObject.FindProperty("m_rotZStart");
			m_rotZEndProp = serializedObject.FindProperty("m_rotZEnd");
			m_rotZCurveProp = serializedObject.FindProperty("m_rotZCurve");
			m_scaleXStartProp = serializedObject.FindProperty("m_scaleXStart");
			m_scaleXEndProp = serializedObject.FindProperty("m_scaleXEnd");
			m_scaleXCurveProp = serializedObject.FindProperty("m_scaleXCurve");
			m_scaleYStartProp = serializedObject.FindProperty("m_scaleYStart");
			m_scaleYEndProp = serializedObject.FindProperty("m_scaleYEnd");
			m_scaleYCurveProp = serializedObject.FindProperty("m_scaleYCurve");
			m_scaleLockedProp = serializedObject.FindProperty("m_scaleLocked");
			m_alphaCurveProp = serializedObject.FindProperty("m_alphaCurve");
			m_alphaGraphicProp = serializedObject.FindProperty("m_alphaGraphic");
			m_alphaCanvasGroupProp = serializedObject.FindProperty("m_alphaCanvasGroup");
			m_setBlocksRaycastsProp = serializedObject.FindProperty("m_setBlocksRaycasts");
			m_uiSkewProp = serializedObject.FindProperty("m_uiSkew");
			m_skewMinHorizontalProp = serializedObject.FindProperty("m_skewMinHorizontal");
			m_skewMaxHorizontalProp = serializedObject.FindProperty("m_skewMaxHorizontal");
			m_skewMinVerticalProp = serializedObject.FindProperty("m_skewMinVertical");
			m_skewMaxVerticalProp = serializedObject.FindProperty("m_skewMaxVertical");
			m_skewCurveHorizontalProp = serializedObject.FindProperty("m_skewCurveHorizontal");
			m_skewCurveVerticalProp = serializedObject.FindProperty("m_skewCurveVertical");
			m_layoutElementProp = serializedObject.FindProperty("m_layoutElement");
			m_animatePreferredWidthProp = serializedObject.FindProperty("m_animatePreferredWidth");
			m_preferredWidthStartProp = serializedObject.FindProperty("m_preferredWidthStart");
			m_preferredWidthEndProp = serializedObject.FindProperty("m_preferredWidthEnd");
			m_preferredWidthCurveProp = serializedObject.FindProperty("m_preferredWidthCurve");
			m_animatePreferredHeightProp = serializedObject.FindProperty("m_animatePreferredHeight");
			m_preferredHeightStartProp = serializedObject.FindProperty("m_preferredHeightStart");
			m_preferredHeightEndProp = serializedObject.FindProperty("m_preferredHeightEnd");
			m_preferredHeightCurveProp = serializedObject.FindProperty("m_preferredHeightCurve");
			m_animateMinWidthProp = serializedObject.FindProperty("m_animateMinWidth");
			m_minWidthStartProp = serializedObject.FindProperty("m_minWidthStart");
			m_minWidthEndProp = serializedObject.FindProperty("m_minWidthEnd");
			m_minWidthCurveProp = serializedObject.FindProperty("m_minWidthCurve");
			m_animateMinHeightProp = serializedObject.FindProperty("m_animateMinHeight");
			m_minHeightStartProp = serializedObject.FindProperty("m_minHeightStart");
			m_minHeightEndProp = serializedObject.FindProperty("m_minHeightEnd");
			m_minHeightCurveProp = serializedObject.FindProperty("m_minHeightCurve");

			m_optionalMouseOverSlaveAnimationProp = serializedObject.FindProperty("m_optionalMouseOverSlaveAnimation");
			m_optionalMouseOverSlaveAnimationResetProp = serializedObject.FindProperty("m_optionalMouseOverSlaveAnimationReset");
		}

		public override void EditSubClass()
		{
			UiSimpleAnimation thisUiSimpleAnimation = (UiSimpleAnimation)target;

			GUILayout.Label("UiSimpleAnimation Basic settings:", EditorStyles.boldLabel);
			EditorGUILayout.PropertyField(m_targetProp);
			if (m_targetProp.objectReferenceValue == null)
			{
				var tf = (RectTransform)thisUiSimpleAnimation.transform;
				var animatedTransform = tf.FindDescendantByName("animated", false);
				m_targetProp.objectReferenceValue = animatedTransform ? animatedTransform : tf;
			}

			EditorGUILayout.PropertyField(m_markTargetForLayoutRebuildProp);

			EditorGUILayout.PropertyField(m_scaleByCanvasScalerProp);
			EditorGUILayout.Space();

			if (thisUiSimpleAnimation is UiSimpleAnimationMouseOver)
			{
				GUILayout.Label("Mouse over settings:", EditorStyles.boldLabel);
				EditorGUILayout.PropertyField(m_optionalMouseOverSlaveAnimationProp);
				EditorGUILayout.PropertyField(m_optionalMouseOverSlaveAnimationResetProp);
				EditorGUILayout.Space();
			}
			
			GUILayout.Label("Properties support:", EditorStyles.boldLabel);
			UiSimpleAnimation.ESupport support = thisUiSimpleAnimation.Support;
			EditorUiUtility.BoolBar(ref support, null, 3);
			m_supportProp.intValue = (int)(object)support;
			EditorGUILayout.Space();

			if( support.HasFlags(UiSimpleAnimation.ESupport.PositionX))
			{
				GUILayout.Label("Position X:", EditorStyles.boldLabel);
				EditorGUILayout.PropertyField(m_posXStartProp, new GUIContent("Start"));
				EditorGUILayout.PropertyField(m_posXEndProp, new GUIContent("End"));
				EditorGUILayout.PropertyField(m_posXCurveProp, new GUIContent("Norm. Curve"));
				EditorGUILayout.Space();
			}

			if( support.HasFlags(UiSimpleAnimation.ESupport.PositionY))
			{
				GUILayout.Label("Position Y:", EditorStyles.boldLabel);
				EditorGUILayout.PropertyField(m_posYStartProp, new GUIContent("Start"));
				EditorGUILayout.PropertyField(m_posYEndProp, new GUIContent("End"));
				EditorGUILayout.PropertyField(m_posYCurveProp, new GUIContent("Norm. Curve"));
				EditorGUILayout.Space();
			}

			if (support.HasFlags(UiSimpleAnimation.ESupport.PositionX) || support.HasFlags(UiSimpleAnimation.ESupport.PositionY))
			{
				EditorGUILayout.PropertyField(m_positionStartReferenceProp, new GUIContent("Start At",
					"Optional: the movement starts where this rect is (the target's centre on its centre, at the start scale) " +
					"instead of at the Start values above. Measured each time the animation begins, also backwards. Usually set " +
					"at runtime (PositionStartReference), e.g. to the button a dialog grows out of."));
				if (m_positionStartReferenceProp.objectReferenceValue != null && !m_positionStartReferenceProp.hasMultipleDifferentValues)
				{
					EditorGUILayout.HelpBox("The Start values above are not used while Start At is set; End still is.", MessageType.Info);
				}
				EditorGUILayout.Space();
			}

			if( support.HasFlags(UiSimpleAnimation.ESupport.RotationZ))
			{
				GUILayout.Label("Rotation Z:", EditorStyles.boldLabel);
				EditorGUILayout.PropertyField(m_rotZStartProp, new GUIContent("Start"));
				EditorGUILayout.PropertyField(m_rotZEndProp, new GUIContent("End"));
				EditorGUILayout.PropertyField(m_rotZCurveProp, new GUIContent("Norm. Curve"));
				EditorGUILayout.Space();
			}
			else
			{
				m_rotZCurveProp.animationCurveValue = new AnimationCurve();
			}

			if( support.HasFlags(UiSimpleAnimation.ESupport.ScaleX | UiSimpleAnimation.ESupport.ScaleY))
			{
				GUILayout.Label("Scale locked:", EditorStyles.boldLabel);
				EditorGUILayout.PropertyField(m_scaleLockedProp);
				EditorGUILayout.Space();
			}

			if( support.HasFlags(UiSimpleAnimation.ESupport.ScaleX) || (support.HasFlags(UiSimpleAnimation.ESupport.ScaleY) && m_scaleLockedProp.boolValue))
			{
				if (m_scaleLockedProp.boolValue)
					GUILayout.Label("Scale:", EditorStyles.boldLabel);
				else
					GUILayout.Label("Scale X:", EditorStyles.boldLabel);

				EditorGUILayout.PropertyField(m_scaleXStartProp, new GUIContent("Start"));
				EditorGUILayout.PropertyField(m_scaleXEndProp, new GUIContent("End"));
				EditorGUILayout.PropertyField(m_scaleXCurveProp, new GUIContent("Norm. Curve"));
				EditorGUILayout.Space();
			}
			else
			{
				m_scaleXCurveProp.animationCurveValue = new AnimationCurve();
			}

			if( support.HasFlags(UiSimpleAnimation.ESupport.ScaleY) && !m_scaleLockedProp.boolValue)
			{
				GUILayout.Label("Scale Y:", EditorStyles.boldLabel);

				EditorGUILayout.PropertyField(m_scaleYStartProp, new GUIContent("Start"));
				EditorGUILayout.PropertyField(m_scaleYEndProp, new GUIContent("End"));
				EditorGUILayout.PropertyField(m_scaleYCurveProp, new GUIContent("Norm. Curve"));
				EditorGUILayout.Space();
			}
			else
			{
				m_scaleYCurveProp.animationCurveValue = new AnimationCurve();
			}

			if( support.HasFlags(UiSimpleAnimation.ESupport.Alpha))
			{
				GUILayout.Label("Alpha:", EditorStyles.boldLabel);
				EditorGUILayout.PropertyField(m_alphaGraphicProp);
				EditorGUILayout.PropertyField(m_alphaCanvasGroupProp);
				EditorGUILayout.PropertyField(m_alphaCurveProp, new GUIContent("Norm. Curve"));
				EditorGUILayout.PropertyField(m_setBlocksRaycastsProp, new GUIContent("Set Blocks Raycasts"));
				EditorGUILayout.Space();
			}
			else
			{
				m_alphaCurveProp.animationCurveValue = new AnimationCurve();
			}
			
			if (support.HasFlags(UiSimpleAnimation.ESupport.Skew))
			{
				GUILayout.Label("Skew:", EditorStyles.boldLabel);
				EditorGUILayout.PropertyField(m_uiSkewProp);
				EditorGUILayout.PropertyField(m_skewMinHorizontalProp);
				EditorGUILayout.PropertyField(m_skewMaxHorizontalProp);
				EditorGUILayout.PropertyField(m_skewMinVerticalProp);
				EditorGUILayout.PropertyField(m_skewMaxVerticalProp);
				EditorGUILayout.PropertyField(m_skewCurveHorizontalProp);
				EditorGUILayout.PropertyField(m_skewCurveVerticalProp);
				EditorGUILayout.Space();
			}

			if (support.HasFlags(UiSimpleAnimation.ESupport.LayoutElement))
			{
				GUILayout.Label("Layout Element:", EditorStyles.boldLabel);
				EditorGUILayout.PropertyField(m_layoutElementProp);
				if (m_layoutElementProp.objectReferenceValue == null)
					m_layoutElementProp.objectReferenceValue = thisUiSimpleAnimation.GetComponent<UnityEngine.UI.LayoutElement>();

				EditorGUILayout.PropertyField(m_animatePreferredWidthProp, new GUIContent("Preferred Width"));
				if (m_animatePreferredWidthProp.boolValue)
				{
					EditorGUI.indentLevel++;
					EditorGUILayout.PropertyField(m_preferredWidthStartProp, new GUIContent("Start"));
					EditorGUILayout.PropertyField(m_preferredWidthEndProp, new GUIContent("End"));
					EditorGUILayout.PropertyField(m_preferredWidthCurveProp, new GUIContent("Norm. Curve"));
					EditorGUI.indentLevel--;
				}

				EditorGUILayout.PropertyField(m_animatePreferredHeightProp, new GUIContent("Preferred Height"));
				if (m_animatePreferredHeightProp.boolValue)
				{
					EditorGUI.indentLevel++;
					EditorGUILayout.PropertyField(m_preferredHeightStartProp, new GUIContent("Start"));
					EditorGUILayout.PropertyField(m_preferredHeightEndProp, new GUIContent("End"));
					EditorGUILayout.PropertyField(m_preferredHeightCurveProp, new GUIContent("Norm. Curve"));
					EditorGUI.indentLevel--;
				}

				EditorGUILayout.PropertyField(m_animateMinWidthProp, new GUIContent("Min Width"));
				if (m_animateMinWidthProp.boolValue)
				{
					EditorGUI.indentLevel++;
					EditorGUILayout.PropertyField(m_minWidthStartProp, new GUIContent("Start"));
					EditorGUILayout.PropertyField(m_minWidthEndProp, new GUIContent("End"));
					EditorGUILayout.PropertyField(m_minWidthCurveProp, new GUIContent("Norm. Curve"));
					EditorGUI.indentLevel--;
				}

				EditorGUILayout.PropertyField(m_animateMinHeightProp, new GUIContent("Min Height"));
				if (m_animateMinHeightProp.boolValue)
				{
					EditorGUI.indentLevel++;
					EditorGUILayout.PropertyField(m_minHeightStartProp, new GUIContent("Start"));
					EditorGUILayout.PropertyField(m_minHeightEndProp, new GUIContent("End"));
					EditorGUILayout.PropertyField(m_minHeightCurveProp, new GUIContent("Norm. Curve"));
					EditorGUI.indentLevel--;
				}

				EditorGUILayout.Space();
			}

		}
	}
}
