using UnityEngine;
using PlotFormer.Game.Input;
using UnityEngine.InputSystem;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.Input.Generated;

namespace PlotFormer.Game.UI
{
    public class UIManager : MonoBehaviour, IService
    {
        [SerializeField] private GameObject mainMenu;

        private MainInput _mainInput;

        private void Awake()
        {
            mainMenu?.SetActive(false);

            _mainInput = InputRegistry.Get<MainInput>();
        }

        private void OnEnable()
        {
            _mainInput.UI.ToggleMainMenu.performed += OnToggleMainMenu;
        }

        private void OnDisable()
        {
            _mainInput.UI.ToggleMainMenu.performed -= OnToggleMainMenu;
        }

        private void OnToggleMainMenu(InputAction.CallbackContext context)
        {
            ToggleMainMenu();
        }

        public void ToggleMainMenu(bool? active = null)
        {
            mainMenu?.SetActive(active ?? !mainMenu.activeSelf);
        }
    }
}