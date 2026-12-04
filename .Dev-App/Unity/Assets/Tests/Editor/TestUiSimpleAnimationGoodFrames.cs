using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GuiToolkit.Test
{
	/// <summary>
	/// Tests for <see cref="UiSimpleAnimationBase.WaitForGoodFrames"/>: a played animation shows its start and waits for that
	/// many good frames in a row (at most <see cref="UiSimpleAnimationBase.GoodFrameMaxTime"/> each) before it runs, at most
	/// <see cref="UiSimpleAnimationBase.GoodFramesMaxWait"/>, so the long frames of loading something don't swallow it.
	///
	/// The frames are the test's own (the animation's frame clock is put in), and each frame updates the animations by hand.
	/// The animations scale from 0 to 1 in one second, linearly, so the scale tells how far they ran.
	/// </summary>
	[EditorAware]
	public class TestUiSimpleAnimationGoodFrames
	{
		private const float Good = 1f / 60f;
		private const float Bad = 0.2f;

		private readonly List<Object> m_created = new();
		private Func<float> m_savedDeltaTime;
		private Func<int> m_savedFrameCount;
		private Func<float> m_savedRealtime;

		private int m_frame;
		private float m_deltaTime;
		private float m_realtime;

		private static readonly MethodInfo s_update = typeof(UiSimpleAnimationBase).GetMethod("Update",
			BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(float) }, null);

		[SetUp]
		public void SetUp()
		{
			m_savedDeltaTime = UiSimpleAnimationBase.s_unscaledDeltaTime;
			m_savedFrameCount = UiSimpleAnimationBase.s_frameCount;
			m_savedRealtime = UiSimpleAnimationBase.s_realtime;
			m_frame = 10;
			m_deltaTime = Good;
			m_realtime = 100f;
			UiSimpleAnimationBase.s_unscaledDeltaTime = () => m_deltaTime;
			UiSimpleAnimationBase.s_frameCount = () => m_frame;
			UiSimpleAnimationBase.s_realtime = () => m_realtime;
		}

		[TearDown]
		public void TearDown()
		{
			UiSimpleAnimationBase.s_unscaledDeltaTime = m_savedDeltaTime;
			UiSimpleAnimationBase.s_frameCount = m_savedFrameCount;
			UiSimpleAnimationBase.s_realtime = m_savedRealtime;

			foreach (var obj in m_created)
			{
				if (obj != null)
					Object.DestroyImmediate(obj);
			}

			m_created.Clear();
		}

		[Test]
		public void WithoutWaiting_ItRunsRightAway()
		{
			var animation = Create(0);
			animation.Play();

			NextFrame(Good, 0.5f, animation);

			Assert.AreEqual(0.5f, Scale(animation), 0.001f);
		}

		[Test]
		public void ItShowsItsStartUntilEnoughGoodFrames_ThenRuns()
		{
			var animation = Create(3);
			animation.Play();
			// the frame Play was called in doesn't count
			Update(animation, 0.5f);
			Assert.AreEqual(0f, Scale(animation), 0.001f, "the frame of Play");

			NextFrame(Good, 0.5f, animation);
			NextFrame(Good, 0.5f, animation);
			Assert.AreEqual(0f, Scale(animation), 0.001f, "two good frames");
			Assert.IsTrue(animation.IsPlaying);
			Assert.IsTrue(animation.IsWaitingForGoodFrames);

			// the third lets go, without running yet
			NextFrame(Good, 0.5f, animation);
			Assert.AreEqual(0f, Scale(animation), 0.001f, "the third good frame");
			Assert.IsFalse(animation.IsWaitingForGoodFrames);

			NextFrame(Good, 0.5f, animation);
			Assert.AreEqual(0.5f, Scale(animation), 0.001f, "after the wait");
		}

		[Test]
		public void ALongFrame_StartsTheCountOver()
		{
			var animation = Create(3);
			animation.Play();

			NextFrame(Good, 0.5f, animation);
			NextFrame(Good, 0.5f, animation);
			NextFrame(Bad, 0.5f, animation);
			NextFrame(Good, 0.5f, animation);
			NextFrame(Good, 0.5f, animation);
			Assert.IsTrue(animation.IsWaitingForGoodFrames, "two good frames since the long one");

			NextFrame(Good, 0.5f, animation);
			NextFrame(Good, 0.5f, animation);
			Assert.AreEqual(0.5f, Scale(animation), 0.001f);
		}

		[Test]
		public void WithoutGoodFrames_ItRunsAfterTheLongestWait()
		{
			var animation = Create(3);
			animation.GoodFramesMaxWait = 1.5f;
			animation.Play();

			for (var i = 0; i < 7; i++)
				NextFrame(Bad, 0.2f, animation);
			Assert.IsTrue(animation.IsWaitingForGoodFrames, "1.4 s");

			NextFrame(Bad, 0.2f, animation);
			Assert.IsFalse(animation.IsWaitingForGoodFrames, "1.6 s");
			NextFrame(Bad, 0.2f, animation);
			Assert.AreEqual(0.2f, Scale(animation), 0.001f);
		}

		[Test]
		public void TheGoodFrameTime_IsTheAnimations()
		{
			var animation = Create(2);
			animation.GoodFrameMaxTime = 0.25f;
			animation.Play();

			NextFrame(Bad, 0.5f, animation);
			NextFrame(Bad, 0.5f, animation);
			NextFrame(Bad, 0.5f, animation);

			Assert.AreEqual(0.5f, Scale(animation), 0.001f);
		}

		[Test]
		public void ASlave_WaitsWithItsMaster_AndStartsInTheSameFrame()
		{
			var master = Create(2);
			var slave = Create(0);
			master.SlaveAnimations.Add(slave);
			master.Play();

			// the slave before its master in every frame: it must not run in the frame its master lets go
			NextFrame(Good, 0.25f, slave, master);
			NextFrame(Good, 0.25f, slave, master);
			Assert.AreEqual(0f, Scale(slave), 0.001f, "while the master waits and lets go");

			NextFrame(Good, 0.25f, slave, master);
			Assert.AreEqual(0.25f, Scale(master), 0.001f, "master");
			Assert.AreEqual(0.25f, Scale(slave), 0.001f, "slave");
		}

		[Test]
		public void Stopped_ItWaitsNoMore()
		{
			var animation = Create(3);
			animation.Play();
			NextFrame(Good, 0.5f, animation);

			animation.Stop();

			Assert.IsFalse(animation.IsPlaying);
			Assert.IsFalse(animation.IsWaitingForGoodFrames);
		}

		[Test]
		public void PlayedAgain_ItWaitsAgain()
		{
			var animation = Create(2);
			animation.Play();
			for (var i = 0; i < 3; i++)
				NextFrame(Good, 0.1f, animation);
			Assert.IsFalse(animation.IsWaitingForGoodFrames);

			animation.Play(true);

			Assert.IsTrue(animation.IsWaitingForGoodFrames);
		}

		private UiSimpleAnimation Create( int _waitForGoodFrames )
		{
			var go = new GameObject("Animated", typeof(RectTransform));
			m_created.Add(go);
			var animation = go.AddComponent<UiSimpleAnimation>();
			animation.Target = (RectTransform)go.transform;
			animation.Duration = 1f;
			animation.Support = UiSimpleAnimation.ESupport.ScaleX;
			animation.ScaleXStart = 0f;
			animation.ScaleXEnd = 1f;
			animation.ScaleXCurve = AnimationCurve.Linear(0, 0, 1, 1);
			animation.WaitForGoodFrames = _waitForGoodFrames;
			return animation;
		}

		private void NextFrame( float _unscaledDeltaTime, float _timeDelta, params UiSimpleAnimationBase[] _animations )
		{
			m_frame++;
			m_deltaTime = _unscaledDeltaTime;
			m_realtime += _unscaledDeltaTime;
			foreach (var animation in _animations)
				Update(animation, _timeDelta);
		}

		private static void Update( UiSimpleAnimationBase _animation, float _timeDelta ) => s_update.Invoke(_animation, new object[] { _timeDelta });

		private static float Scale( UiSimpleAnimation _animation ) => _animation.Target.localScale.x;
	}
}
