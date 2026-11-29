using UnityEngine;

public class ViewModelBootstrapInitialization : ViewModelAbstract
{
	public GameObject BootstrapInitializationPart1;
	public GameObject BootstrapInitializationPart2;
	public GameObject BootstrapInitializationPart3;

	public GameObject TextSavingProcessIcon;
	public GameObject Gear;

	public ViewModelBootstrapInitialization(GameObject canvas)
	{
		BootstrapInitializationPart1 = FindDeepGameObject(canvas, "BootstrapInitializationPart1");
		BootstrapInitializationPart2 = FindDeepGameObject(canvas, "BootstrapInitializationPart2");
		BootstrapInitializationPart3 = FindDeepGameObject(canvas, "BootstrapInitializationPart3");

		TextSavingProcessIcon = FindDeepGameObject(canvas, "TextSavingProcessIcon");
		Gear = FindDeepGameObject(canvas, "Gear");
	}

}