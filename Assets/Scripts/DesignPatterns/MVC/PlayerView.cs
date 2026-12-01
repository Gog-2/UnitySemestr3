using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.MVC
{
    public class PlayerView : MonoBehaviour
    {
        [SerializeField] private Image _fillImage;
        [SerializeField] private float _fillDuration = 0.3f;

        private PlayerModel _model;
        private bool _subscribed;

        public void Bind(PlayerModel model)
        {
            Unsubscribe();

            _model = model;
            _fillImage.fillAmount = 1f;

            if (isActiveAndEnabled)
            {
                Subscribe();
            }
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
            _fillImage.DOKill();
        }

        private void Subscribe()
        {
            if (_model == null || _subscribed)
            {
                return;
            }

            _model.HealthChanged += HandleHealthChanged;
            _subscribed = true;
        }

        private void Unsubscribe()
        {
            if (_model == null || !_subscribed)
            {
                return;
            }

            _model.HealthChanged -= HandleHealthChanged;
            _subscribed = false;
        }

        private void HandleHealthChanged(int health, int maxHealth)
        {
            _fillImage.DOKill();
            _fillImage.DOFillAmount((float)health / maxHealth, _fillDuration);
        }
    }
}
