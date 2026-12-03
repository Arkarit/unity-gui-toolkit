using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GuiToolkit.Test
{
	/// <summary>
	/// Tests for <see cref="UiReferencedSizeFitter.WrapAbove"/>, the balanced wrapping of a button's label.
	///
	/// The setup is a button as the library builds them: a root with the fitter, a label stretched inside it
	/// with the same inset as the fitter's padding, a fixed height. Every test asks what a player would see:
	/// how wide the button gets, how many lines the label shows, and at which font size.
	///
	/// Heights: at 30 pt a line is about 36 high, so a label of 70 (button 80) holds two lines, one of 60
	/// only one - the label's height decides how many lines there may be.
	///
	/// "Balanced" is checked the only way that does not depend on a font's exact metrics: the width found is
	/// the narrowest with that many lines, so a few pixels less would need another line.
	/// </summary>
	[EditorAware]
	public class TestUiReferencedSizeFitterWrap
	{
		private const float Padding = 20f;
		private const float VerticalInset = 5f;
		private const float FontSize = 30f;

		private const string Short = "Add Skill";
		private const string Medium = "Add Connection and Skill";
		private const string Long = "This is a really very long button text that should never be one endless line";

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
		public void WithoutWrapAbove_TheTextStaysOnOneLine()
		{
			var (fitter, text) = CreateButton(70f, -1f, 2000f);

			Layout(fitter, text, Medium);

			Assert.AreEqual(1, LineCount(text));
			Assert.AreEqual(SingleLineWidth(text) + 2f * Padding, Width(fitter), 0.5f);
		}

		[Test]
		public void AShortText_BelowWrapAbove_StaysOnOneLine()
		{
			var (fitter, text) = CreateButton(70f, 300f, 2000f);

			Layout(fitter, text, Short);

			Assert.AreEqual(1, LineCount(text));
			Assert.AreEqual(SingleLineWidth(text) + 2f * Padding, Width(fitter), 0.5f);
		}

		[Test]
		public void ALongerText_IsWrappedIntoBalancedLines()
		{
			var (fitter, text) = CreateButton(80f, 300f, 2000f);

			Layout(fitter, text, Medium);

			Assert.AreEqual(2, LineCount(text));
			Assert.LessOrEqual(Width(fitter), 300f, "Two lines fit below Wrap Above, so the button stays below it.");
			AssertNarrowestForItsLines(fitter, text);
		}

		[Test]
		public void TheHeight_CapsTheLines_AndTheButtonGetsWiderInstead()
		{
			// About two lines high: the long text would need more lines at the wrap width, so it takes two
			// and grows beyond Wrap Above, still balanced.
			var (fitter, text) = CreateButton(80f, 300f, 2000f);

			Layout(fitter, text, Long);

			Assert.AreEqual(2, LineCount(text));
			Assert.Greater(Width(fitter), 300f);
			AssertNarrowestForItsLines(fitter, text);
		}

		[Test]
		public void AOneLineLabel_GetsWiderInsteadOfWrapping()
		{
			// Only one line high: wrapping would not fit, so the text stays on one line and the button
			// takes its single-line width, beyond Wrap Above.
			var (fitter, text) = CreateButton(70f, 300f, 2000f);

			Layout(fitter, text, Medium);

			Assert.AreEqual(1, LineCount(text));
			Assert.AreEqual(FontSize, text.fontSize, 0.01f);
			Assert.Greater(Width(fitter), 300f);
		}

		[Test]
		public void MoreHeight_AllowsMoreLines()
		{
			var (fitter, text) = CreateButton(130f, 300f, 2000f);

			Layout(fitter, text, Long);

			Assert.AreEqual(3, LineCount(text));
			AssertNarrowestForItsLines(fitter, text);
		}

		[Test]
		public void WithAutoSize_TheTextKeepsItsMaximumSize()
		{
			var (fitter, text) = CreateButton(80f, 300f, 2000f);
			text.enableAutoSizing = true;
			text.fontSizeMin = 8f;
			text.fontSizeMax = FontSize;

			Layout(fitter, text, Long);

			Assert.AreEqual(FontSize, text.fontSize, 0.01f, "The width is chosen so the text fits at full size.");
			Assert.AreEqual(2, LineCount(text));
		}

		[Test]
		public void AtMaxWidth_AutoSizeTakesOver()
		{
			// One line high and a narrow maximum: nothing fits at full size, so the button stops at its maximum
			// and TMP shrinks the text into it.
			var (fitter, text) = CreateButton(40f, 300f, 400f);
			text.enableAutoSizing = true;
			text.fontSizeMin = 8f;
			text.fontSizeMax = FontSize;

			Layout(fitter, text, Long);

			Assert.AreEqual(400f, Width(fitter), 0.01f);
			Assert.Less(text.fontSize, FontSize);
		}

		[Test]
		public void WithoutWordWrapping_NothingIsWrapped()
		{
			var (fitter, text) = CreateButton(70f, 300f, 2000f);
			SetWordWrapping(text, false);

			Layout(fitter, text, Medium);

			Assert.AreEqual(1, LineCount(text));
			Assert.AreEqual(SingleLineWidth(text) + 2f * Padding, Width(fitter), 0.5f);
		}

		[Test]
		public void UnderALayoutGroup_TheGroupGetsTheBalancedWidth()
		{
			var bar = new GameObject("Bar", typeof(RectTransform));
			bar.transform.SetParent(CreateCanvas().transform, false);
			((RectTransform)bar.transform).sizeDelta = new Vector2(1600f, 90f);
			var group = bar.AddComponent<HorizontalLayoutGroup>();
			group.childControlWidth = true;
			group.childControlHeight = false;
			group.childForceExpandWidth = false;

			var (fitter, text) = CreateButton(80f, 300f, 2000f, bar.transform);
			text.text = Medium;
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)bar.transform);

			Assert.IsTrue(fitter.IsControlledByParent(RectTransform.Axis.Horizontal));
			Assert.AreEqual(2, LineCount(text));
			AssertNarrowestForItsLines(fitter, text);
		}

		private (UiReferencedSizeFitter fitter, TextMeshProUGUI text) CreateButton( float _height, float _wrapAbove,
			float _maxWidth, Transform _parent = null )
		{
			var button = new GameObject("Button", typeof(RectTransform));
			button.transform.SetParent(_parent != null ? _parent : CreateCanvas().transform, false);
			var buttonRect = (RectTransform)button.transform;
			buttonRect.sizeDelta = new Vector2(100f, _height);

			var label = new GameObject("Label", typeof(RectTransform));
			label.transform.SetParent(button.transform, false);
			var labelRect = (RectTransform)label.transform;
			labelRect.anchorMin = Vector2.zero;
			labelRect.anchorMax = Vector2.one;
			labelRect.offsetMin = new Vector2(Padding, VerticalInset);
			labelRect.offsetMax = new Vector2(-Padding, -VerticalInset);

			var text = label.AddComponent<TextMeshProUGUI>();
			text.fontSize = FontSize;
			text.enableAutoSizing = false;
			text.alignment = TextAlignmentOptions.Center;
			SetWordWrapping(text, true);

			var fitter = button.AddComponent<UiReferencedSizeFitter>();
			var serialized = new SerializedObject(fitter);
			serialized.FindProperty("m_paddingLeft").floatValue = Padding;
			serialized.FindProperty("m_paddingRight").floatValue = Padding;
			serialized.ApplyModifiedPropertiesWithoutUndo();
			fitter.Reference = labelRect;
			fitter.HorizontalFit = UiReferencedSizeFitter.EFitMode.PreferredSize;
			fitter.MaxWidth = _maxWidth;
			fitter.WrapAbove = _wrapAbove;

			return (fitter, text);
		}

		private GameObject CreateCanvas()
		{
			var canvas = new GameObject("Canvas", typeof(Canvas));
			m_created.Add(canvas);
			return canvas;
		}

		private static void Layout( UiReferencedSizeFitter _fitter, TMP_Text _text, string _s )
		{
			_text.text = _s;
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)_fitter.transform);
			// Auto size is resolved when TMP lays out its mesh, not by the layout pass.
			_text.ForceMeshUpdate();
		}

		private static float Width( UiReferencedSizeFitter _fitter ) => ((RectTransform)_fitter.transform).rect.width;

		private static float SingleLineWidth( TMP_Text _text ) =>
			_text.GetPreferredValues(_text.text, Mathf.Infinity, Mathf.Infinity).x;

		private static int LineCount( TMP_Text _text )
		{
			_text.ForceMeshUpdate();
			return _text.textInfo.lineCount;
		}

		// A few pixels narrower must cost a line: otherwise the width was not the narrowest, and the lines
		// were not balanced.
		private static void AssertNarrowestForItsLines( UiReferencedSizeFitter _fitter, TMP_Text _text )
		{
			float area = Width(_fitter) - 2f * Padding;
			float atWidth = _text.GetPreferredValues(_text.text, area, Mathf.Infinity).y;
			float narrower = _text.GetPreferredValues(_text.text, area - 3f, Mathf.Infinity).y;
			Assert.Greater(narrower, atWidth + 1f,
				$"At {area:F1} the text is {atWidth:F1} high, 3 px narrower {narrower:F1}: not the narrowest width.");
		}

		private static void SetWordWrapping( TMP_Text _text, bool _wrap )
		{
#if UNITY_6000_0_OR_NEWER
			_text.textWrappingMode = _wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
#else
			_text.enableWordWrapping = _wrap;
#endif
		}
	}
}
