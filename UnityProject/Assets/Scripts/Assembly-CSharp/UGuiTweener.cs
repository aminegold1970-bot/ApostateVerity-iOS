using System.Collections;
using UnityEngine;

public class UGuiTweener : MonoBehaviour
{
	public bool playOnStart;

	public float alltime = 2f;

	[Header("anchoredPosition")]
	public bool enableMoveTween = true;

	public Vector2 moveFrom;

	public Vector2 moveTo;

	[Header("localScale")]
	public bool enableScaleTween = true;

	public Vector3 scaleFrom = Vector3.one;

	public Vector3 scaleTo = Vector3.one * 1.2f;

	[Header("CanvasGroup.alpha")]
	public bool enableAlphaTween = true;

	public float alphaFrom;

	public float alphaTo = 1f;

	private RectTransform rect;

	private CanvasGroup canvasGroup;

	private Coroutine playingCoroutine;

	private void Awake()
	{
		rect = GetComponent<RectTransform>();
		if (enableAlphaTween)
		{
			canvasGroup = GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = base.gameObject.AddComponent<CanvasGroup>();
			}
		}
	}

	private void Start()
	{
		if (playOnStart)
		{
			PlayAll(alltime);
		}
	}

	public void PlayAll(float duration, bool reverse = false)
	{
		StopCurrent();
		playingCoroutine = StartCoroutine(Co_PlayAll(duration, reverse));
	}

	public void PlayMove(float duration, bool reverse = false)
	{
		if (enableMoveTween)
		{
			StopCurrent();
			playingCoroutine = StartCoroutine(Co_PlayMove(duration, reverse));
		}
	}

	public void PlayScale(float duration, bool reverse = false)
	{
		if (enableScaleTween)
		{
			StopCurrent();
			playingCoroutine = StartCoroutine(Co_PlayScale(duration, reverse));
		}
	}

	public void PlayAlpha(float duration, bool reverse = false)
	{
		if (enableAlphaTween)
		{
			StopCurrent();
			playingCoroutine = StartCoroutine(Co_PlayAlpha(duration, reverse));
		}
	}

	public void reset_all()
	{
		if (enableMoveTween)
		{
			rect.anchoredPosition = moveFrom;
		}
		if (enableScaleTween)
		{
			rect.localScale = scaleFrom;
		}
		if (enableAlphaTween)
		{
			canvasGroup.alpha = alphaFrom;
		}
	}

	private void StopCurrent()
	{
		if (playingCoroutine != null)
		{
			StopCoroutine(playingCoroutine);
		}
	}

	private IEnumerator Co_PlayAll(float duration, bool reverse)
	{
		float t = 0f;
		Vector2 startPos = (reverse ? moveTo : moveFrom);
		Vector2 endPos = (reverse ? moveFrom : moveTo);
		Vector3 startScale = (reverse ? scaleTo : scaleFrom);
		Vector3 endScale = (reverse ? scaleFrom : scaleTo);
		float startAlpha = (reverse ? alphaTo : alphaFrom);
		float endAlpha = (reverse ? alphaFrom : alphaTo);
		while (t < duration)
		{
			t += Time.deltaTime;
			float t2 = Mathf.Clamp01(t / duration);
			if (enableMoveTween)
			{
				rect.anchoredPosition = Vector2.LerpUnclamped(startPos, endPos, t2);
			}
			if (enableScaleTween)
			{
				rect.localScale = Vector3.LerpUnclamped(startScale, endScale, t2);
			}
			if (enableAlphaTween)
			{
				canvasGroup.alpha = Mathf.LerpUnclamped(startAlpha, endAlpha, t2);
			}
			yield return null;
		}
		if (enableMoveTween)
		{
			rect.anchoredPosition = endPos;
		}
		if (enableScaleTween)
		{
			rect.localScale = endScale;
		}
		if (enableAlphaTween)
		{
			canvasGroup.alpha = endAlpha;
		}
	}

	private IEnumerator Co_PlayMove(float duration, bool reverse)
	{
		float t = 0f;
		Vector2 startPos = (reverse ? moveTo : moveFrom);
		Vector2 endPos = (reverse ? moveFrom : moveTo);
		while (t < duration)
		{
			t += Time.deltaTime;
			float t2 = Mathf.Clamp01(t / duration);
			rect.anchoredPosition = Vector2.LerpUnclamped(startPos, endPos, t2);
			yield return null;
		}
		rect.anchoredPosition = endPos;
	}

	private IEnumerator Co_PlayScale(float duration, bool reverse)
	{
		float t = 0f;
		Vector3 startScale = (reverse ? scaleTo : scaleFrom);
		Vector3 endScale = (reverse ? scaleFrom : scaleTo);
		while (t < duration)
		{
			t += Time.deltaTime;
			float t2 = Mathf.Clamp01(t / duration);
			rect.localScale = Vector3.LerpUnclamped(startScale, endScale, t2);
			yield return null;
		}
		rect.localScale = endScale;
	}

	private IEnumerator Co_PlayAlpha(float duration, bool reverse)
	{
		float t = 0f;
		float startA = (reverse ? alphaTo : alphaFrom);
		float endA = (reverse ? alphaFrom : alphaTo);
		while (t < duration)
		{
			t += Time.deltaTime;
			float t2 = Mathf.Clamp01(t / duration);
			canvasGroup.alpha = Mathf.LerpUnclamped(startA, endA, t2);
			yield return null;
		}
		canvasGroup.alpha = endA;
	}
}
