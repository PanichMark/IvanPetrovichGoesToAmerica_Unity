using UnityEngine;

public class ViewModelMenuMainReadNews : ViewModelAbstract
{
	public GameObject ButtonCloseMainMenuReadNews;
	public GameObject TextButtonCloseMainMenuReadNews;

	public GameObject ButtonYouTube;
	public GameObject ButtonGitHub;
	public GameObject ButtonDTF;

	public GameObject TextReadNews;

	public ViewModelMenuMainReadNews(GameObject canvas)
	{
		ButtonCloseMainMenuReadNews = FindDeepGameObject(canvas, "ButtonCloseMainMenuReadNews");
		TextButtonCloseMainMenuReadNews = FindDeepGameObject(canvas, "TextButtonCloseMainMenuReadNews");

		ButtonYouTube = FindDeepGameObject(canvas, "YouTube");
		ButtonGitHub = FindDeepGameObject(canvas, "GitHub");
		ButtonDTF = FindDeepGameObject(canvas, "DTF");

		TextReadNews = FindDeepGameObject(canvas, "TextReadNews");
	}
}
