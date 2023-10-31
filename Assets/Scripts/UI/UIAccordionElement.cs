using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI.Tweens;
using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UI
{
	[RequireComponent(typeof(RectTransform)), RequireComponent(typeof(LayoutElement))]
	public class UIAccordionElement : Toggle {

		[SerializeField] private float m_MinHeight = 1.1f;
		
		private UIAccordion m_Accordion;
		private RectTransform m_RectTransform;
		private LayoutElement m_LayoutElement;
		
		[NonSerialized]
		private readonly TweenRunner<FloatTween> m_FloatTweenRunner;
        private List<Vector2> originSize = new List<Vector2>();

        protected UIAccordionElement()
		{
			if (this.m_FloatTweenRunner == null)
				this.m_FloatTweenRunner = new TweenRunner<FloatTween>();
			
			this.m_FloatTweenRunner.Init(this);
		}

        protected override void Awake()
        {
            base.Awake();
            base.transition = Transition.None;
            base.toggleTransition = ToggleTransition.None;
            this.m_Accordion = this.gameObject.GetComponentInParent<UIAccordion>();
            this.m_RectTransform = this.transform as RectTransform;
            this.m_LayoutElement = this.gameObject.GetComponent<LayoutElement>();
            this.onValueChanged.AddListener(OnValueChanged);

            // BSEO : Minor bug fix -- 2016
            // Without null checking, NullReferenceException would occur when you close the app.
            if (!Utility.Instance) return;
            Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
            {
                for (int chapterIndex = 1; chapterIndex < transform.childCount; chapterIndex++)
                {
                    for (int stageIndex = 0; stageIndex < transform.GetChild(chapterIndex).childCount; stageIndex++)
                    {
                        originSize.Add(transform.GetChild(chapterIndex).GetChild(stageIndex).GetComponent<RectTransform>().sizeDelta);
                        transform.GetChild(chapterIndex).GetChild(stageIndex).GetComponent<RectTransform>().sizeDelta = Vector2.zero;
                    }
                }
            });
        }

        #if UNITY_EDITOR
        protected override void OnValidate()
		{
			base.OnValidate();
			
			if (this.group == null)
			{
				ToggleGroup tg = this.GetComponentInParent<ToggleGroup>();
				
				if (tg != null)
				{
					this.group = tg;
				}
			}
			
			LayoutElement le = this.gameObject.GetComponent<LayoutElement>();
			
			if (le != null)
			{
				if (this.isOn)
				{
                    le.preferredHeight = -1f;
				}
				else
				{
					le.preferredHeight = this.m_MinHeight;
				}
			}

            //Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
            //{
            //    LayoutElement[] leChildren = this.transform.GetChild(2).gameObject.GetComponentsInChildren<LayoutElement>();
            //    Debug.Log("leChildren.Length" + leChildren.Length);
            //    for (int i = 0; i < leChildren.Length; i++)
            //    {
            //        if (leChildren[i] != null)
            //        {
            //            if (this.isOn)
            //            {
            //                leChildren[i].preferredHeight = -1f;
            //            }
            //            else
            //            {
            //                leChildren[i].preferredHeight = this.m_MinHeight;
            //            }
            //        }
            //    }
            //});
        }
        #endif  

        public void OnValueChanged(bool state)
		{
            if (this.m_LayoutElement == null)
				return;
			
			UIAccordion.Transition transition = (this.m_Accordion != null) ? this.m_Accordion.transition : UIAccordion.Transition.Instant;

            if (transition == UIAccordion.Transition.Instant)
			{
				if (state)
				{
					this.m_LayoutElement.preferredHeight = -1f;
				}
				else
				{
					this.m_LayoutElement.preferredHeight = this.m_MinHeight;
				}
			}
			else if (transition == UIAccordion.Transition.Tween)
			{
				if (state)
				{
					this.StartTween(this.m_MinHeight, this.GetExpandedHeight());
                    for (int chapterIndex = 1; chapterIndex < transform.childCount; chapterIndex++)
                    {
                        for (int stageIndex = 0; stageIndex < transform.GetChild(chapterIndex).childCount; stageIndex++)
                            transform.GetChild(chapterIndex).GetChild(stageIndex).GetComponent<RectTransform>().sizeDelta = originSize[stageIndex];
                    }
                }
				else 
				{
					this.StartTween(this.m_RectTransform.rect.height, this.m_MinHeight);
                    StartCoroutine(fold());
                }
			}
            
        }
        //IEnumerator spread()
        //{

        //    yield return null;
        //}
        IEnumerator fold()
        {
            float foldSpeed = 0;
            float max = 2f;
            while (foldSpeed <= max)
            {
                for (int chapterIndex = 1; chapterIndex < transform.childCount; chapterIndex++)
                {
                    for (int stageIndex = 0; stageIndex < transform.GetChild(chapterIndex).childCount; stageIndex++)
                        transform.GetChild(chapterIndex).GetChild(stageIndex).GetComponent<RectTransform>().sizeDelta = Vector2.Lerp(originSize[stageIndex], new Vector2(originSize[stageIndex].x, 0f), foldSpeed);
                    //transform.GetChild(chapterIndex).GetChild(stageIndex).GetComponent<RectTransform>() 을 한번만 받아놓고 쓰고싶은데 
                    //그런데 받아놔도 어차피 sizedelta를 적용하려면 GetComponent<RectTransform>().sizeDelta = 받아놓은사이즈; 해야하지않나
                }
                foldSpeed += 4f * Time.deltaTime;
                yield return null;
            }
        }
		
        //void OnPointerClick()
        //{
        //    this.isOn = !this.isOn;
        //}

		protected float GetExpandedHeight()
		{
			if (this.m_LayoutElement == null)
				return this.m_MinHeight;
			
			float originalPrefH = this.m_LayoutElement.preferredHeight;
			this.m_LayoutElement.preferredHeight = -1f;
			float h = LayoutUtility.GetPreferredHeight(this.m_RectTransform);
			this.m_LayoutElement.preferredHeight = originalPrefH;
			
			return h;
		}


        protected void StartTween(float startFloat, float targetFloat)
		{
			float duration = (this.m_Accordion != null) ? this.m_Accordion.transitionDuration : 0.3f;
			
			FloatTween info = new FloatTween
			{
				duration = duration,
				startFloat = startFloat,
				targetFloat = targetFloat
			};
			info.AddOnChangedCallback(SetHeight);
			info.ignoreTimeScale = true;
			this.m_FloatTweenRunner.StartTween(info);
		}
		
		protected void SetHeight(float height)
		{
			if (this.m_LayoutElement == null)
				return;
				
			this.m_LayoutElement.preferredHeight = height;
		}
	}
}