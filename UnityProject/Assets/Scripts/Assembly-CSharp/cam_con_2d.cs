using UnityEngine;
using UnityEngine.InputSystem;

public class cam_con_2d : MonoBehaviour
{
	public cha_con cha_con;

	public Transform target;

	public Camera cam;

	public float cam_dis = 17f;

	public float cam_fov = 20f;

	public float cam_height = 1.5f;

	public float cam_bias = 0.7f;

	public float face_dir;

	public InputAction action_move;

	public InputAction action_melee;

	public InputAction action_interact;

	public InputAction action_jump;

	public InputAction action_dodge;

	public InputAction action_defend;

	public InputAction action_heal;

	public InputAction action_menu;

	public InputAction action_map;

	public InputAction action_submit;

	public Vector2 input_move;

	public bool is_crouch;

	public bool is_defend;

	public bool is_heal;

	private Vector3 cur_cam_pos;

	private Vector3 final_cam_pos;

	public float cam_pos_limit_left;

	public float cam_pos_limit_right;

	public bool limit_cam_pos;

	private void Start()
	{
		base.transform.parent = null;
		cur_cam_pos = base.transform.position;
		InputActionAsset actions = InputSystem.actions;
		if (actions == null)
		{
			actions = Resources.Load<InputActionAsset>("InputSystem_Actions");
			if (actions != null)
			{
				InputSystem.actions = actions;
				actions.Enable();
			}
		}
		if (actions != null)
		{
			action_move = FindAction(actions, "Move");
			action_melee = FindAction(actions, "Melee");
			action_interact = FindAction(actions, "Interact");
			action_jump = FindAction(actions, "Jump");
			action_dodge = FindAction(actions, "Dodge");
			action_defend = FindAction(actions, "Defend");
			action_heal = FindAction(actions, "Heal");
			action_menu = FindAction(actions, "Menu");
			action_map = FindAction(actions, "Map");
			action_submit = FindAction(actions, "Submit");
		}
		if ((bool)scene_con.sc && scene_con.sc.scene_cam_fov > 1f)
		{
			cam.fieldOfView = scene_con.sc.scene_cam_fov;
		}
	}

	private void Update()
	{
		if (game_manager.gm == null || in_game_ui.igu == null)
		{
			return;
		}
		if (game_manager.gm.in_info)
		{
			if (WasPressed(action_submit) || MobileInput.ConsumeSubmit())
			{
				in_game_ui.igu.hide_item_info();
			}
		}
		else if (game_manager.gm.in_talk)
		{
			if (WasPressed(action_submit) || MobileInput.ConsumeSubmit())
			{
				in_game_ui.igu.submit_talk();
			}
		}
		else
		{
			if (game_manager.gm.in_loading || game_manager.gm.in_pray || game_manager.gm.in_event)
			{
				MobileInput.ResetHeld();
				return;
			}
			if (WasPressed(action_menu) || MobileInput.ConsumeMenu())
			{
				if (!game_manager.gm.in_pause)
				{
					in_game_ui.igu.pause_game();
				}
				else
				{
					if (in_game_ui.igu.setting_bar.activeSelf)
					{
						settings_ui component = in_game_ui.igu.setting_bar.GetComponent<settings_ui>();
						if ((bool)component)
						{
							component.save_setting_data();
						}
					}
					in_game_ui.igu.back_to_game();
				}
			}
			if (game_manager.gm.in_pause)
			{
				MobileInput.ResetHeld();
				return;
			}
			is_crouch = false;
			is_defend = false;
			is_heal = false;
			Vector2 gamepadMove = ReadVector(action_move);
			Vector2 touchMove = MobileInput.Move;
			input_move = ((touchMove.sqrMagnitude > gamepadMove.sqrMagnitude) ? touchMove : gamepadMove);
			input_move = Vector2.ClampMagnitude(input_move, 1f);
			if (input_move.y < -0.5f)
			{
				is_crouch = true;
			}
			if (WasPressed(action_melee) || MobileInput.ConsumeMelee())
			{
				cha_con.cha_do_melee();
			}
			if (WasPressed(action_jump) || MobileInput.ConsumeJump())
			{
				cha_con.cha_do_jump();
			}
			if (WasPressed(action_interact) || MobileInput.ConsumeInteract())
			{
				cha_con.cha_do_interact();
			}
			if (WasPressed(action_dodge) || MobileInput.ConsumeDodge())
			{
				cha_con.cha_do_dodge();
			}
			if (IsPressed(action_defend) || MobileInput.DefendHeld)
			{
				is_defend = true;
			}
			if (IsPressed(action_heal) || MobileInput.HealHeld)
			{
				is_heal = true;
			}
			if (Time.time - cha_con.dodge_time > 0.7f)
			{
				if (!cha_con.is_crouch && is_crouch && !is_defend)
				{
					cha_con.cha_do_crouch();
				}
				if (!cha_con.is_defend && is_defend)
				{
					cha_con.cha_do_defend();
				}
				if (!cha_con.is_heal && is_heal)
				{
					cha_con.cha_do_heal();
				}
			}
			cha_con.is_defend = is_defend;
			cha_con.is_crouch = is_crouch;
			cha_con.is_heal = is_heal;
			cha_con.input_dir = input_move;
		}
	}

	private static InputAction FindAction(InputActionAsset asset, string actionName)
	{
		if (asset == null)
		{
			return null;
		}
		try
		{
			return asset.FindAction(actionName);
		}
		catch
		{
			return null;
		}
	}

	private static bool WasPressed(InputAction action)
	{
		return action != null && action.WasPressedThisFrame();
	}

	private static bool IsPressed(InputAction action)
	{
		return action != null && action.IsPressed();
	}

	private static Vector2 ReadVector(InputAction action)
	{
		if (action == null)
		{
			return Vector2.zero;
		}
		try
		{
			return action.ReadValue<Vector2>();
		}
		catch
		{
			return Vector2.zero;
		}
	}

	private void FixedUpdate()
	{
		if (game_manager.gm.in_event || !target)
		{
			return;
		}
		if (input_move.x > 0.8f)
		{
			face_dir = 1f;
		}
		else if (input_move.x < -0.8f)
		{
			face_dir = -1f;
		}
		if (game_manager.gm.in_talk)
		{
			final_cam_pos = target.position + Vector3.up * 0.7f - Vector3.forward * cam_dis;
			cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 10f, Time.fixedDeltaTime * 1f);
			cur_cam_pos = Vector3.Lerp(cur_cam_pos, final_cam_pos, Time.fixedDeltaTime * 1f);
			cur_cam_pos.x = Mathf.Lerp(cur_cam_pos.x, final_cam_pos.x, Time.fixedDeltaTime * 1f);
			cur_cam_pos.z = Mathf.Lerp(cur_cam_pos.z, final_cam_pos.z, Time.fixedDeltaTime * 1f);
		}
		else if (game_manager.gm.in_pray)
		{
			final_cam_pos = target.position + Vector3.up * 0.5f + Vector3.right * 1f - Vector3.forward * cam_dis;
			cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 9f, Time.fixedDeltaTime * 1.6f);
			cur_cam_pos = Vector3.Lerp(cur_cam_pos, final_cam_pos, Time.fixedDeltaTime * 2f);
			cur_cam_pos.x = Mathf.Lerp(cur_cam_pos.x, final_cam_pos.x, Time.fixedDeltaTime * 3f);
			cur_cam_pos.z = Mathf.Lerp(cur_cam_pos.z, final_cam_pos.z, Time.fixedDeltaTime * 3f);
		}
		else
		{
			final_cam_pos = target.position + Vector3.up * cam_height + Vector3.right * face_dir * cam_bias - Vector3.forward * cam_dis;
			if ((bool)scene_con.sc && scene_con.sc.road_port_all.Length >= 2)
			{
				if (final_cam_pos.x > scene_con.sc.road_port_all[1].position.x - 3f)
				{
					final_cam_pos.x = scene_con.sc.road_port_all[1].position.x - 3f;
				}
				if (final_cam_pos.x < scene_con.sc.road_port_all[0].position.x + 3f)
				{
					final_cam_pos.x = scene_con.sc.road_port_all[0].position.x + 3f;
				}
			}
			if (limit_cam_pos && Mathf.Abs(cam_pos_limit_left) > 0f && Mathf.Abs(cam_pos_limit_right) > 0f)
			{
				if (final_cam_pos.x > cam_pos_limit_right - 3f)
				{
					final_cam_pos.x = cam_pos_limit_right - 3f;
				}
				if (final_cam_pos.x < cam_pos_limit_left + 3f)
				{
					final_cam_pos.x = cam_pos_limit_left + 3f;
				}
			}
			if (scene_con.sc.scene_cam_fov > 1f)
			{
				cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, scene_con.sc.scene_cam_fov, Time.fixedDeltaTime * 1f);
			}
			else
			{
				cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, cam_fov, Time.fixedDeltaTime * 1f);
			}
			cur_cam_pos = Vector3.Lerp(cur_cam_pos, final_cam_pos, Time.fixedDeltaTime * 5f);
			cur_cam_pos.x = Mathf.Lerp(cur_cam_pos.x, final_cam_pos.x, Time.fixedDeltaTime * 15f);
			cur_cam_pos.z = Mathf.Lerp(cur_cam_pos.z, final_cam_pos.z, Time.fixedDeltaTime * 15f);
		}
		base.transform.position = cur_cam_pos;
	}
}
