using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class SkillTreeScreen : MonoBehaviour
    {
        private static readonly ConfirmText _respecText = new ConfirmText(
            "RESET SKILLS?",
            "All spent Ember comes back, and you can choose again.",
            "YES, RESET"
        );

        [SerializeField]
        private PopPanel _popup;

        [SerializeField]
        private SkillGraphView _graph;

        [SerializeField]
        private SkillDetailPanel _detail;

        [SerializeField]
        private UpgradePage _upgrades;

        [SerializeField]
        private ActiveSkillPicker _activePicker;

        [SerializeField]
        private GameObject _skillsPage;

        [SerializeField]
        private Button _skillsTab;

        [SerializeField]
        private Button _weaponTab;

        [SerializeField]
        private Button _respec;

        [SerializeField]
        private Button _close;

        [SerializeField]
        private TMP_Text _wallet;

        [SerializeField]
        private string _walletFormat = "EMBER {0}   SCRAP {1}";

        private ConfirmDialog _confirm;
        private SkillNodeData[] _nodes;
        private int _ember;

        public event Action<string> UnlockRequested;

        public event Action<string> UpgradeRequested;

        public event Action RespecRequested;

        public event Action<int> ActivePicked;

        public event Action<int> WeaponPicked;

        public event Action WeaponActionPressed;

        public event Action Closed;

        public void Build(SkillNodeData[] nodes, SkillLinkData[] links)
        {
            _nodes = nodes;
            _graph.Build(nodes, links);
        }

        public void Open()
        {
            _popup.Show();
            ShowSkills(true);
            _graph.ShowStart();
        }

        public void ShowActivePicker(bool isVisible, int selected)
        {
            _activePicker.Show(isVisible, selected);
        }

        public void Close()
        {
            _popup.Hide();
        }

        public void Refresh(WeaponPageData page, int ember, int scrap)
        {
            _ember = ember;
            _wallet.text = string.Format(_walletFormat, ember, scrap);
            _upgrades.Refresh(page, scrap);
            ShowDetail(_graph.SelectedIndex);
        }

        private void ShowDetail(int index)
        {
            _detail.gameObject.SetActive(index >= 0);
            if (index >= 0)
            {
                _detail.Show(_nodes[index], _ember);
            }

            _graph.Refresh(_ember);
        }

        private void ShowSkills(bool isSkills)
        {
            _skillsPage.SetActive(isSkills);
            _upgrades.gameObject.SetActive(!isSkills);
        }

        private void OnBack()
        {
            if (_confirm.IsOpen)
            {
                _confirm.Close();
                return;
            }

            Closed?.Invoke();
        }

        private void OnUnlock()
        {
            UnlockRequested?.Invoke(_nodes[_graph.SelectedIndex].NodeId);
        }

        private void Awake()
        {
            _confirm = ConfirmDialog.Create(transform);
            BackKey.Attach(gameObject, () => true, OnBack);
            _graph.Selected += ShowDetail;
            _detail.UnlockPressed += OnUnlock;
            _upgrades.BuyPressed += trackId => UpgradeRequested?.Invoke(trackId);
            _upgrades.WeaponPicked += index => WeaponPicked?.Invoke(index);
            _upgrades.WeaponActionPressed += () => WeaponActionPressed?.Invoke();
            _skillsTab.onClick.AddListener(() => ShowSkills(true));
            _weaponTab.onClick.AddListener(() => ShowSkills(false));
            _activePicker.Picked += index => ActivePicked?.Invoke(index);
            _respec.onClick.AddListener(() => _confirm.Ask(_respecText, () => RespecRequested?.Invoke()));
            _close.onClick.AddListener(() => Closed?.Invoke());
        }
    }
}
