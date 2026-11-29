using System.Collections;

public interface IJsonSaveLoad
{
	IEnumerator SaveJsonData(JsonSavefileData data);
	IEnumerator LoadJsonData(JsonSavefileData data);
}