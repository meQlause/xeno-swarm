using System;
using System.Collections.Generic;
using ALS.Core;
using ALS.Progression;
using UnityEngine;

namespace ALS.Game
{
    public class ItemPickupField : MonoBehaviour
    {
        private readonly List<GameObject> _live = new List<GameObject>();
        private readonly List<ItemDrop> _drops = new List<ItemDrop>();
        private readonly Dictionary<ItemKind, Stack<GameObject>> _spare = new Dictionary<ItemKind, Stack<GameObject>>();
        private Transform _player;
        private ISpawner _spawner;

        [SerializeField]
        private ItemPickupData _data;

        public event Action<ItemDrop> Collected;

        public void Bind(Transform player, ISpawner spawner)
        {
            _player = player;
            _spawner = spawner;
        }

        public void Drop(Vector3 position, ItemDrop drop)
        {
            var item = Obtain(drop.Kind);
            if (item == null)
            {
                return;
            }

            item.transform.position = new Vector3(position.x, _data.Height, position.z);
            item.SetActive(true);
            _live.Add(item);
            _drops.Add(drop);
        }

        private GameObject Obtain(ItemKind kind)
        {
            if (_spare.TryGetValue(kind, out var stack) && stack.Count > 0)
            {
                return stack.Pop();
            }

            var prefab = _data.PrefabFor(kind);
            return _live.Count >= _data.Cap || prefab == null ? null : _spawner.Spawn(prefab);
        }

        private void Update()
        {
            if (_player == null)
            {
                return;
            }

            var target = _player.position;
            target.y = _data.Height;
            for (var index = _live.Count - 1; index >= 0; index--)
            {
                Pull(index, target);
            }
        }

        private void Pull(int index, Vector3 target)
        {
            var pickup = _live[index].transform;
            var distance = Vector3.Distance(pickup.position, target);
            var state = PickupMagnet.Classify(distance, _data.ContactDistance, _data.PullRadius);
            if (state == MagnetState.Touching)
            {
                Collect(index);
            }
            else if (state == MagnetState.Pulling)
            {
                pickup.position = Vector3.MoveTowards(pickup.position, target, _data.PullSpeed * Time.deltaTime);
            }
        }

        private void Collect(int index)
        {
            var drop = _drops[index];
            var item = _live[index];
            _live.RemoveAt(index);
            _drops.RemoveAt(index);
            item.SetActive(false);
            if (!_spare.TryGetValue(drop.Kind, out var stack))
            {
                stack = new Stack<GameObject>();
                _spare[drop.Kind] = stack;
            }

            stack.Push(item);
            Collected?.Invoke(drop);
        }
    }
}
