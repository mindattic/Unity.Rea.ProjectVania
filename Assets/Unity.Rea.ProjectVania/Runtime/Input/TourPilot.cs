using System;
using System.Collections.Generic;
using Unity.Rea.ProjectVania.Core.Display;
using Unity.Rea.ProjectVania.Core.Input;

namespace Unity.Rea.ProjectVania
{
    /// <summary>
    /// The self-playing showcase (owner 2026-12-18, U.VAN-T93), started with <see cref="Argument"/>: a scripted player
    /// presses the same keys a player would, one frame per 60 Hz step, through player one's <see cref="PlayerInput"/>,
    /// so everything it shows is the game's own path. It runs, jumps and wall-slides, drives each character, steps the
    /// camera through its modes, zooms and turns it, slides the quick bar, walks the menu, types in the console and
    /// scrolls the map editor, then resets and loops (about three minutes a lap). Nothing is saved or painted.
    /// The first real key, button, click or wheel notch ends it: that input is held back until released, then the
    /// real device drives from where the tour left off.
    /// </summary>
    public sealed class TourPilot : IInputDevice
    {
        public const string Argument = "--tour";

        const int StepsPerSecond = 60;
        const int TapSteps = 4;

        readonly IInputDevice _real;
        readonly List<Key[]> _steps;
        readonly InputFrame _probe = new InputFrame();
        int _at;
        bool _releasing;

        /// <summary>Whether this run was started with <see cref="Argument"/>.</summary>
        public static bool Requested() => Array.IndexOf(Environment.GetCommandLineArgs(), Argument) >= 0;

        public TourPilot(IInputDevice real)
            : this(real, Showcase())
        {
        }

        public TourPilot(IInputDevice real, List<Key[]> steps)
        {
            _real = real ?? throw new ArgumentNullException(nameof(real));
            _steps = steps ?? throw new ArgumentNullException(nameof(steps));
            if (_steps.Count == 0) throw new ArgumentException("A tour needs at least one step.", nameof(steps));
        }

        /// <summary>Whether the tour still drives (false once real input took over).</summary>
        public bool Touring { get; private set; } = true;

        /// <summary>Steps in one lap of the tour.</summary>
        public int Length => _steps.Count;

        public void Sample(InputFrame frame)
        {
            if (!Touring)
            {
                _real.Sample(frame);
                return;
            }

            _probe.Clear();
            _real.Sample(_probe);
            if (_releasing || AnyPressed(_probe))
            {
                // The input that ended the tour reaches nothing until it is let go, so Esc or Space does not also act.
                _releasing = AnyPressed(_probe);
                if (!_releasing)
                {
                    Touring = false;
                    UnityEngine.Debug.Log("ProjectVania: tour ended by real input; the player drives now.");
                }

                frame.PadConnected = _probe.PadConnected;
                return;
            }

            foreach (var key in _steps[_at])
            {
                frame.Set(key);
            }

            frame.PadConnected = _probe.PadConnected;
            frame.SetMouse(PixelPerfect.ReferenceWidth / 2f, PixelPerfect.ReferenceHeight / 2f);
            _at = (_at + 1) % _steps.Count;
        }

        static bool AnyPressed(InputFrame frame)
        {
            if (frame.Wheel != 0)
            {
                return true;
            }

            var any = false;
            frame.ForEachKeyDown(_ => any = true);
            if (any)
            {
                return true;
            }

            foreach (PadButton button in Enum.GetValues(typeof(PadButton)))
            {
                if (frame.IsDown(button))
                {
                    return true;
                }
            }

            foreach (MouseButton button in Enum.GetValues(typeof(MouseButton)))
            {
                if (frame.IsDown(button))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The lap: input.json's default bindings, pressed as a player would.</summary>
        public static List<Key[]> Showcase()
        {
            var t = new Script();
            t.Wait(2.5);

            // Running and jumping, both ways, and a kneel.
            t.Run(Key.D, 4.0, 1.1);
            t.Run(Key.A, 4.0, 0.9);
            t.Hold(1.2, Key.S);
            t.Wait(0.6);
            t.Run(Key.D, 5.0, 0.7);
            t.Run(Key.A, 3.0, 0.0);
            t.Wait(1.0);

            // Every character in turn.
            for (var i = 0; i < 3; i++)
            {
                t.Tap(Key.OemCloseBrackets);
                t.Wait(1.2);
                t.Run(Key.D, 2.5, 0.8);
                t.Run(Key.A, 2.5, 1.0);
                t.Wait(0.6);
            }

            // The camera: locked on the player (LoosePlayer, LooseCursor, Free, LockPlayer), then back to the loose follow.
            for (var i = 0; i < 3; i++)
            {
                t.Tap(Key.C);
                t.Wait(0.4);
            }

            t.Run(Key.D, 3.5, 0.9);
            t.Run(Key.A, 3.5, 0.9);
            t.Tap(Key.C);
            t.Wait(1.0);

            // Zoom in and turn, then undo each by the same number of steps.
            t.Hold(0.8, Key.OemPlus);
            t.Wait(0.5);
            t.Hold(0.6, Key.Insert);
            t.Run(Key.D, 2.5, 0.8);
            t.Hold(0.6, Key.PageUp);
            t.Wait(0.4);
            t.Hold(0.8, Key.OemMinus);
            t.Wait(1.0);

            // The quick bar.
            t.Tap(Key.U);
            t.Wait(3.0);
            t.Tap(Key.U);
            t.Wait(1.5);

            // The menu: down to Video, open it, back up, down to Audio, back to Game and out (never selecting Quit or
            // Fullscreen, and leaving Game highlighted for the next lap).
            t.Tap(Key.Escape);
            t.Wait(1.5);
            t.Tap(Key.Down);
            t.Wait(0.8);
            t.Tap(Key.Enter);
            t.Wait(1.5);
            t.Tap(Key.Down);
            t.Wait(0.8);
            t.Tap(Key.Left);
            t.Wait(1.0);
            t.Tap(Key.Down);
            t.Wait(0.6);
            t.Tap(Key.Down);
            t.Wait(0.8);
            t.Tap(Key.Up);
            t.Wait(0.6);
            t.Tap(Key.Up);
            t.Wait(1.0);
            t.Tap(Key.Escape);
            t.Wait(1.5);

            // The console: the version and a coloured history, then closed again.
            t.Tap(Key.OemTilde);
            t.Wait(4.0);
            t.Type(Key.V, Key.E, Key.R);
            t.Tap(Key.Enter);
            t.Wait(1.5);
            t.Type(Key.C, Key.O, Key.N, Key.S, Key.O, Key.L, Key.E, Key.Space, Key.H, Key.I, Key.S, Key.T, Key.O, Key.R, Key.Y, Key.Space, Key.Y, Key.E, Key.L, Key.L, Key.O, Key.W);
            t.Tap(Key.Enter);
            t.Wait(3.0);
            t.Tap(Key.OemTilde);
            t.Wait(3.0);

            // The map editor: scroll the map and step the palette, then back to play.
            t.Tap(Key.M);
            t.Wait(1.5);
            t.Repeat(Key.D, 6, 0.35);
            t.Repeat(Key.S, 3, 0.35);
            t.Repeat(Key.A, 6, 0.35);
            t.Repeat(Key.W, 3, 0.35);
            t.Wait(1.0);
            t.Tap(Key.M);
            t.Wait(1.5);

            // A last run, then reset for the next lap.
            t.Run(Key.D, 4.0, 0.8);
            t.Run(Key.A, 4.0, 0.8);
            t.Tap(Key.R);
            t.Wait(1.5);
            return t.Steps;
        }

        /// <summary>Builds a lap one 60 Hz step at a time.</summary>
        sealed class Script
        {
            public List<Key[]> Steps { get; } = new List<Key[]>();

            static int StepsFor(double seconds) => Math.Max(1, (int)Math.Round(seconds * StepsPerSecond));

            public void Wait(double seconds) => Hold(seconds);

            public void Hold(double seconds, params Key[] keys)
            {
                for (var i = StepsFor(seconds); i > 0; i--)
                {
                    Steps.Add(keys);
                }
            }

            /// <summary>Pressed for a few steps, then let go for as long, so the next press is a new edge.</summary>
            public void Tap(Key key)
            {
                for (var i = 0; i < TapSteps; i++) Steps.Add(new[] { key });
                for (var i = 0; i < TapSteps; i++) Steps.Add(Array.Empty<Key>());
            }

            public void Type(params Key[] keys)
            {
                foreach (var key in keys)
                {
                    Tap(key);
                    Wait(0.12);
                }
            }

            public void Repeat(Key key, int times, double every)
            {
                for (var i = 0; i < times; i++)
                {
                    Tap(key);
                    Wait(every);
                }
            }

            /// <summary>Holds <paramref name="direction"/>, jumping every <paramref name="jumpEvery"/> seconds (0: never).</summary>
            public void Run(Key direction, double seconds, double jumpEvery)
            {
                var period = jumpEvery > 0 ? StepsFor(jumpEvery) : int.MaxValue;
                var running = new[] { direction };
                var jumping = new[] { direction, Key.Space };
                for (var i = 0; i < StepsFor(seconds); i++)
                {
                    var phase = i % period;
                    Steps.Add(i >= period / 2 && phase < 12 ? jumping : running);
                }
            }
        }
    }
}
