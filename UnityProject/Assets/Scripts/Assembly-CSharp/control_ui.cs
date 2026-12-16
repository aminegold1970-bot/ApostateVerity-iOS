using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class control_ui : MonoBehaviour
{
	public InputActionAsset inputActions;

	public Button button_attack;

	public Text bindingText_attack;

	public Button button_jump;

	public Text bindingText_jump;

	public Button button_dodge;

	public Text bindingText_dodge;

	public Button button_interact;

	public Text bindingText_interact;

	public Button button_heal;

	public Text bindingText_heal;

	public Button button_defend;

	public Text bindingText_defend;

	public Button resetButton;

	private InputAction actionToRebind;

	private int bindingIndex;

	private string saveKey = "rebinds";

	public GameObject control_ui_bar;

	public GameObject control_type_bar;

	public GameObject keytype_title_keyboard;

	public GameObject keytype_title_gamepad;

	public GameObject control_rebinding_bar;

	public GameObject control_waiting_bar;

	public GameObject setting_bar;

	public GameObject keytype_default_selected;

	public GameObject rebind_default_selected;

	public static bool in_rebinding;

	private void Start()
	{
		actionToRebind = inputActions.FindAction("Player/Heal");
		bindingIndex = 1;
		resetButton.onClick.AddListener(() =>
		{
			ResetBindings();
		});
		button_attack.onClick.AddListener(() =>
		{
			rebind_attack();
		});
		button_jump.onClick.AddListener(() =>
		{
			rebind_jump();
		});
		button_dodge.onClick.AddListener(() =>
		{
			rebind_dodge();
		});
		button_interact.onClick.AddListener(() =>
		{
			rebind_interact();
		});
		button_heal.onClick.AddListener(() =>
		{
			rebind_heal();
		});
		button_defend.onClick.AddListener(() =>
		{
			rebind_defend();
		});
		LoadBindings();
		UpdateBindingDisplay();
	}

	public void ui_keyboard_rebind()
	{
		bindingIndex = 1;
		control_rebinding_bar.SetActive(value: true);
		control_type_bar.SetActive(value: false);
		UpdateBindingDisplay();
		EventSystem.current.SetSelectedGameObject(rebind_default_selected);
		audio_manager.am.play_audio_ui("click");
		keytype_title_gamepad.SetActive(value: false);
		keytype_title_keyboard.SetActive(value: true);
	}

	public void ui_gamepad_rebind()
	{
		bindingIndex = 0;
		control_rebinding_bar.SetActive(value: true);
		control_type_bar.SetActive(value: false);
		UpdateBindingDisplay();
		EventSystem.current.SetSelectedGameObject(rebind_default_selected);
		audio_manager.am.play_audio_ui("click");
		keytype_title_gamepad.SetActive(value: true);
		keytype_title_keyboard.SetActive(value: false);
	}

	public void ui_backtokeytype()
	{
		control_rebinding_bar.SetActive(value: false);
		control_type_bar.SetActive(value: true);
		control_waiting_bar.SetActive(value: false);
		EventSystem.current.SetSelectedGameObject(keytype_default_selected);
		audio_manager.am.play_audio_ui("back");
	}

	public void ui_backtosetting()
	{
		control_ui_bar.SetActive(value: false);
		ui_backtokeytype();
		setting_bar.SetActive(value: true);
		audio_manager.am.play_audio_ui("back");
	}

	private void rebind_attack()
	{
		actionToRebind = inputActions.FindAction("Player/Melee");
		bindingText_attack.text = "...";
		StartRebind();
	}

	private void rebind_jump()
	{
		actionToRebind = inputActions.FindAction("Player/Jump");
		bindingText_jump.text = "...";
		StartRebind();
	}

	private void rebind_dodge()
	{
		actionToRebind = inputActions.FindAction("Player/Dodge");
		bindingText_dodge.text = "...";
		StartRebind();
	}

	private void rebind_interact()
	{
		actionToRebind = inputActions.FindAction("Player/Interact");
		bindingText_interact.text = "...";
		StartRebind();
	}

	private void rebind_heal()
	{
		actionToRebind = inputActions.FindAction("Player/Heal");
		bindingText_heal.text = "...";
		StartRebind();
	}

	private void rebind_defend()
	{
		actionToRebind = inputActions.FindAction("Player/Defend");
		bindingText_defend.text = "...";
		StartRebind();
	}

	private void OnEnable()
	{
		control_rebinding_bar.SetActive(value: false);
		control_type_bar.SetActive(value: true);
		control_waiting_bar.SetActive(value: false);
		EventSystem.current.SetSelectedGameObject(keytype_default_selected);
	}

	private void UpdateBindingDisplay()
	{
		string text = "?";
		actionToRebind = inputActions.FindAction("Player/Melee");
		text = actionToRebind.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		bindingText_attack.text = text;
		actionToRebind = inputActions.FindAction("Player/Jump");
		text = actionToRebind.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		bindingText_jump.text = text;
		actionToRebind = inputActions.FindAction("Player/Dodge");
		text = actionToRebind.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		bindingText_dodge.text = text;
		actionToRebind = inputActions.FindAction("Player/Interact");
		text = actionToRebind.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		bindingText_interact.text = text;
		actionToRebind = inputActions.FindAction("Player/Heal");
		text = actionToRebind.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		bindingText_heal.text = text;
		actionToRebind = inputActions.FindAction("Player/Defend");
		text = actionToRebind.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		bindingText_defend.text = text;
	}

	private void StartRebind()
	{
		if (actionToRebind == null)
		{
			return;
		}
		audio_manager.am.play_audio_ui("click");
		in_rebinding = true;
		actionToRebind.Disable();
		control_rebinding_bar.SetActive(value: false);
		control_waiting_bar.SetActive(value: true);
		if (bindingIndex == 1)
		{
			actionToRebind.PerformInteractiveRebinding(bindingIndex).WithControlsExcluding("<Mouse>/position").WithControlsExcluding("<Mouse>/delta")
				.WithControlsHavingToMatchPath("<Keyboard>")
				.WithTimeout(5f)
				.OnMatchWaitForAnother(0.1f)
				.OnComplete((InputActionRebindingExtensions.RebindingOperation operation) =>
				{
					operation.Dispose();
					SaveBindings();
					actionToRebind.Enable();
					EndRebind();
					audio_manager.am.play_audio_ui("click");
				})
				.OnCancel((InputActionRebindingExtensions.RebindingOperation operation) =>
				{
					operation.Dispose();
					actionToRebind.Enable();
					EndRebind();
					audio_manager.am.play_audio_ui("back");
				})
				.Start();
		}
		else
		{
			actionToRebind.PerformInteractiveRebinding(bindingIndex).WithControlsExcluding("<Mouse>/position").WithControlsExcluding("<Mouse>/delta")
				.WithControlsExcluding("<Mouse>")
				.WithControlsHavingToMatchPath("<Gamepad>")
				.WithTimeout(5f)
				.OnMatchWaitForAnother(0.1f)
				.OnComplete((InputActionRebindingExtensions.RebindingOperation operation) =>
				{
					operation.Dispose();
					SaveBindings();
					actionToRebind.Enable();
					EndRebind();
					audio_manager.am.play_audio_ui("click");
				})
				.OnCancel((InputActionRebindingExtensions.RebindingOperation operation) =>
				{
					operation.Dispose();
					actionToRebind.Enable();
					EndRebind();
					audio_manager.am.play_audio_ui("back");
				})
				.Start();
		}
	}

	private void EndRebind()
	{
		UpdateBindingDisplay();
		control_waiting_bar.SetActive(value: false);
		control_rebinding_bar.SetActive(value: true);
		in_rebinding = false;
	}

	private void ResetBindings()
	{
		inputActions.RemoveAllBindingOverrides();
		PlayerPrefs.DeleteKey(saveKey);
		UpdateBindingDisplay();
		audio_manager.am.play_audio_ui("click");
	}

	private void SaveBindings()
	{
		string value = inputActions.SaveBindingOverridesAsJson();
		PlayerPrefs.SetString(saveKey, value);
		PlayerPrefs.Save();
	}

	public void LoadBindings()
	{
		if (PlayerPrefs.HasKey(saveKey))
		{
			string json = PlayerPrefs.GetString(saveKey);
			inputActions.LoadBindingOverridesFromJson(json);
			UpdateBindingDisplay();
		}
	}
}
