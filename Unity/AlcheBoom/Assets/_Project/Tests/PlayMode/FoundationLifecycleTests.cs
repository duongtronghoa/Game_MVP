using System.Collections;
using AlcheBoom.Bootstrap;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AlcheBoom.Tests.PlayMode
{
    public sealed class FoundationLifecycleTests
    {
        private Keyboard addedKeyboard;
        private Keyboard previousKeyboard;

        [SetUp]
        public void SetUp()
        {
            previousKeyboard = Keyboard.current;
            addedKeyboard = InputSystem.AddDevice<Keyboard>();
            addedKeyboard.MakeCurrent();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (FoundationSession session in Object.FindObjectsByType<FoundationSession>(FindObjectsSortMode.None)) session.StopSession();
            if (addedKeyboard != null && addedKeyboard.added) InputSystem.RemoveDevice(addedKeyboard);
            if (previousKeyboard != null && previousKeyboard.added) previousKeyboard.MakeCurrent();
        }

        [UnityTest]
        public IEnumerator BootstrapLoadsOneSessionAndResetsTwentyTimes()
        {
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Bootstrap.unity");
            for (int i = 0; i < 120 && SceneManager.GetActiveScene().name != "FoundationSandbox"; i++) yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("FoundationSandbox"));
            yield return null;
            FoundationSession[] sessions = Object.FindObjectsByType<FoundationSession>(FindObjectsSortMode.None);
            Assert.That(sessions.Length, Is.EqualTo(1));
            FoundationSession session = sessions[0];
            Assert.That(session.IsStarted, Is.True, session.Error);
            Assert.That(Camera.main, Is.Not.Null);
            Assert.That(Camera.main.orthographic, Is.True);
            for (int i = 0; i < 20; i++)
            {
                session.enabled = false;
                Assert.That(session.IsStarted, Is.False);
                Assert.That(session.Snapshot.Revision, Is.Zero);
                session.enabled = true;
                Assert.That(session.IsStarted, Is.True, session.Error);
                Assert.That(session.Snapshot.Revision, Is.Zero);
                yield return null;
                Assert.That(Object.FindObjectsByType<FoundationSession>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
            }
            session.HandleFocus(false);
            yield return null;
            Assert.That(session.Snapshot.Input.Suspended, Is.True);
            session.HandleFocus(true);
            yield return null;
            Assert.That(session.Snapshot.Input.Suspended, Is.True);
            session.ResumeInput();
            yield return null;
            Assert.That(session.Snapshot.Input.Suspended, Is.False);
        }

        [UnityTest]
        public IEnumerator SandboxDirectReloadAndMissingFixtureAreSafe()
        {
            for (int i = 0; i < 2; i++)
            {
                yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/FoundationSandbox.unity");
                yield return null;
                Assert.That(Object.FindObjectsByType<FoundationSession>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
            }
            FoundationSession session = Object.FindFirstObjectByType<FoundationSession>();
            session.StopSession();
            LogAssert.Expect(LogType.Error, "Foundation configuration: Missing generated KB-01 JSON. Run tools/sync-kb01.ps1 and assign Data/FoundationInput.json.");
            Assert.That(session.StartSession(null), Is.False);
            Assert.That(session.Error, Does.Contain("KB-01"));
            Assert.That(session.IsStarted, Is.False);
        }
    }
}
