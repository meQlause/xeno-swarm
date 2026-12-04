using ALS.Core;
using ALS.Progression;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class AmmoPickupTests
    {
        [Test]
        public void BindingKeepsTheReceiverForPickingUp()
        {
            var host = new GameObject("ammo");
            var pickup = host.AddComponent<AmmoPickup>();
            pickup.Bind(new FullReceiver(), host.transform);
            Assert.IsTrue(host.activeSelf);
            Object.DestroyImmediate(host);
        }

        private sealed class FullReceiver : IAmmoReceiver
        {
            public bool AddAmmoShare(float share)
            {
                return false;
            }
        }
    }
}
