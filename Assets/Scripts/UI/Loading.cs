using System.Collections;
using UnityEngine;
using UnityEngine.UI;

using Robot.Singleton;

namespace Robot.GUI {
    internal class Loading : MonoBehaviour
    {
        int indexOfGuide = 0;
        void Start()
        {
            #region set Loading

            int numberOfGuides = GUIAgent.Instance.GuiObjects["UI/Loading/Tutorial/Guides"].transform.childCount;
            GUIAgent.Instance.addListener("UI", "Loading/Tutorial/Background", () => {
                if (indexOfGuide+1 >= numberOfGuides) return;
                GUIAgent.Instance.GuiObjects[string.Format("UI/Loading/Tutorial/Guides/Guide ({0})", indexOfGuide + 1)].SetActive(false);
                GUIAgent.Instance.GuiObjects[string.Format("UI/Loading/Tutorial/Guides/Guide ({0})", indexOfGuide + 2)].SetActive(true);
                indexOfGuide++;
                if(indexOfGuide + 1 == numberOfGuides)
                {
                    GUIAgent.Instance.GuiObjects["UI/Loading/Tutorial/Skip"].SetActive(false);
                }
            });

            GUIAgent.Instance.addListener("UI", "Loading/Tutorial/Skip", () => {
                GUIAgent.Instance.GuiObjects["UI/Loading/Tutorial"].SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/Loading"].SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial"].SetActive(true);
                indexOfGuide = 0;
            });

            GUIAgent.Instance.addListener("UI", "Loading/Tutorial/Guides/Guide (4)/GameStart", () => {
                GUIAgent.Instance.GuiObjects["UI/Loading/Tutorial"].SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/Loading"].SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial"].SetActive(true);
                indexOfGuide = 0;
            });
                #endregion
            }

        private void OnEnable()
        {
            if(!PlayerPrefs.HasKey("hasRobot") || PlayerPrefs.GetInt("hasRobot") == 0)
            {
                GUIAgent.Instance.GuiObjects["UI/Loading"].transform.Find("Background").gameObject.SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/Loading"].transform.Find("Icon").gameObject.SetActive(false);
            }
        }


    }
}
