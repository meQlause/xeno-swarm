using System.Collections.Generic;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class WeaponPortraits
    {
        private const int FlightWidth = 384;
        private const int FlightHeight = 240;
        private const int SmallWidth = 192;
        private const int SmallHeight = 120;
        private const float HopTurn = 360f;

        private readonly WeaponPortraitSet _set;
        private readonly Dictionary<string, WeaponShape> _shapes = new Dictionary<string, WeaponShape>();
        private readonly WeaponPortrait _flight;
        private readonly WeaponPortrait _card;
        private readonly WeaponPortrait _next;
        private bool _isNextTurning;

        public WeaponPortraits(WeaponPortraitSet set)
        {
            _set = set;
            _flight = new WeaponPortrait(set.Shading, FlightWidth, FlightHeight);
            _card = new WeaponPortrait(set.Shading, SmallWidth, SmallHeight);
            _next = new WeaponPortrait(set.Shading, SmallWidth, SmallHeight);
        }

        public Texture Flight => _flight.Texture;

        public Texture Card => _card.Texture;

        public Texture Next => _next.Texture;

        public void Show(string inHandId, string nextId)
        {
            _flight.Show(ShapeOf(inHandId));
            _card.Show(ShapeOf(inHandId));
            _next.Show(ShapeOf(nextId));
            DrawResting(_card);
            DrawResting(_next);
        }

        public void Tick(WeaponSwapMotion motion)
        {
            if (_card.IsLost || _next.IsLost)
            {
                DrawResting(_card);
                DrawResting(_next);
            }

            if (motion.IsCalloutShown)
            {
                _flight.Draw(WeaponFlightView.TurnAt(motion), WeaponChangeLook.ColorFor(motion.Kind));
            }

            TurnNext(motion);
        }

        public void Release()
        {
            _flight.Release();
            _card.Release();
            _next.Release();
        }

        private static void DrawResting(WeaponPortrait portrait) =>
            portrait.Draw(WeaponFlightView.RestTurn, UiPalette.Cooling);

        private void TurnNext(WeaponSwapMotion motion)
        {
            if (motion.IsHopping)
            {
                _isNextTurning = true;
                var turn = WeaponFlightView.RestTurn - new Vector3(0f, HopTurn * motion.Hop, 0f);
                _next.Draw(turn, UiPalette.Cooling);
                return;
            }

            if (_isNextTurning)
            {
                _isNextTurning = false;
                DrawResting(_next);
            }
        }

        private WeaponShape ShapeOf(string weaponId)
        {
            if (!_shapes.TryGetValue(weaponId, out var shape))
            {
                shape = new WeaponShape(_set.ModelOf(weaponId));
                _shapes.Add(weaponId, shape);
            }

            return shape;
        }
    }
}
