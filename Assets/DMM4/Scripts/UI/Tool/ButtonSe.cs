using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Security.Cryptography;
using System.Text;
using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSe : MonoBehaviour, IPointerClickHandler, ISubmitHandler
{
	Selectable Selectable { get { return selectable ?? (selectable = GetComponent<Selectable>()); } }
	Selectable selectable;

	//クリック時のSE
	public AudioClip clicked;

	// クリックイベントでSEを鳴らす
	public void OnPointerClick(PointerEventData data)
	{
		//シングルクリックと左クリックのみに反応
		switch (data.pointerId)
		{
			case -1:
			case 0:
				PlayeSe(clicked);
				break;
			default:
				break;

		}
	}
	// 決定でSEを鳴らす
	public void OnSubmit(BaseEventData eventData)
	{
		PlayeSe(clicked);
	}

	void PlayeSe(AudioClip clip)
	{
		if (Selectable == null) return;
		if (!Selectable.interactable) return;

		if (clip != null)
		{
			SoundManager.Instance.PlaySe(clip);
		}
	}
}