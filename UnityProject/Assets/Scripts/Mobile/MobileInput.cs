using UnityEngine;

public enum MobileAction
{
	Melee,
	Jump,
	Dodge,
	Interact,
	Defend,
	Heal,
	Menu,
	Submit
}

/// <summary>
/// Shared touch state consumed by cam_con_2d. Keeping this separate from the
/// on-screen widgets lets the desktop keyboard/mouse/gamepad paths continue to
/// run exactly as before.
/// </summary>
public static class MobileInput
{
	public static bool Active;

	public static Vector2 Move;

	public static bool DefendHeld;

	public static bool HealHeld;

	private static bool melee;

	private static bool jump;

	private static bool dodge;

	private static bool interact;

	private static bool menu;

	private static bool submit;

	public static void Queue(MobileAction action)
	{
		switch (action)
		{
		case MobileAction.Melee:
			melee = true;
			break;
		case MobileAction.Jump:
			jump = true;
			break;
		case MobileAction.Dodge:
			dodge = true;
			break;
		case MobileAction.Interact:
			interact = true;
			break;
		case MobileAction.Menu:
			menu = true;
			break;
		case MobileAction.Submit:
			submit = true;
			break;
		}
	}

	public static void SetHold(MobileAction action, bool held)
	{
		if (action == MobileAction.Defend)
		{
			DefendHeld = held;
		}
		else if (action == MobileAction.Heal)
		{
			HealHeld = held;
		}
	}

	public static bool ConsumeMelee()
	{
		bool result = melee;
		melee = false;
		return result;
	}

	public static bool ConsumeJump()
	{
		bool result = jump;
		jump = false;
		return result;
	}

	public static bool ConsumeDodge()
	{
		bool result = dodge;
		dodge = false;
		return result;
	}

	public static bool ConsumeInteract()
	{
		bool result = interact;
		interact = false;
		return result;
	}

	public static bool ConsumeMenu()
	{
		bool result = menu;
		menu = false;
		return result;
	}

	public static bool ConsumeSubmit()
	{
		bool result = submit;
		submit = false;
		return result;
	}

	public static void ResetHeld()
	{
		Move = Vector2.zero;
		DefendHeld = false;
		HealHeld = false;
	}

	public static void ResetAll()
	{
		ResetHeld();
		melee = false;
		jump = false;
		dodge = false;
		interact = false;
		menu = false;
		submit = false;
	}
}
