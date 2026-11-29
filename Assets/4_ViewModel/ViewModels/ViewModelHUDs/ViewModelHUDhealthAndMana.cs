using UnityEngine;

public class ViewModelHUDhealthAndMana : ViewModelAbstract
{
	public GameObject HealthBar;
	public GameObject SliderHealthBar;
	public GameObject ManaBar;
	public GameObject SliderManaBar;
	public GameObject SliderManaBarFillArea;
	public GameObject HUDhealthAndManaBars;
	

	public ViewModelHUDhealthAndMana(GameObject canvas)
	{
		HealthBar = FindDeepGameObject(canvas, "HealthBar");
		SliderHealthBar = FindDeepGameObject(canvas, "SliderHealthBar");

		ManaBar = FindDeepGameObject(canvas, "ManaBar");
		SliderManaBar = FindDeepGameObject(canvas, "SliderManaBar");
		SliderManaBarFillArea = FindDeepGameObject(canvas, "SliderManaBarFillArea");

		HUDhealthAndManaBars = FindDeepGameObject(canvas, "HUDhealthAndManaBars");
	}
}