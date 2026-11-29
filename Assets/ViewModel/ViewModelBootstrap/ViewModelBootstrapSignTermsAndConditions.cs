using UnityEngine;

public class ViewModelBootstrapSignTermsAndConditions : ViewModelAbstract
{
	public GameObject TextHeaderTermsAndConditions;
	public GameObject TextTermsAndConditions;

	public GameObject ButtonSign;
	public GameObject TextButtonSign;
	public GameObject ButtonRefuse;
	public GameObject TextButtonRefuse;

	public GameObject ToggleAgreeWithTerms;
	public GameObject TextToggleAgreeWithTerms;

	public ViewModelBootstrapSignTermsAndConditions(GameObject canvas)
	{
		TextHeaderTermsAndConditions = FindDeepGameObject(canvas, "TextHeaderTermsAndConditions");
		TextTermsAndConditions = FindDeepGameObject(canvas, "TextTermsAndConditions");

		ButtonSign = FindDeepGameObject(canvas, "ButtonSign");
		TextButtonSign = FindDeepGameObject(canvas, "TextButtonSign");
		ButtonRefuse = FindDeepGameObject(canvas, "ButtonRefuse");
		TextButtonRefuse = FindDeepGameObject(canvas, "TextButtonRefuse");

		ToggleAgreeWithTerms = FindDeepGameObject(canvas, "ToggleAgreeWithTerms");
		TextToggleAgreeWithTerms = FindDeepGameObject(canvas, "TextToggleAgreeWithTerms");
	}
}
