using UnityEngine;

public class ViewModelBootstrapChooseFirstLanguage : ViewModelAbstract
{
	public GameObject ButtonRussianLangauge;
	public GameObject ButtonEnglishLanguage;

	public ViewModelBootstrapChooseFirstLanguage(GameObject canvas)
	{
		ButtonRussianLangauge = FindDeepGameObject(canvas, "Russian");
		ButtonEnglishLanguage = FindDeepGameObject(canvas, "English");
	}
}
