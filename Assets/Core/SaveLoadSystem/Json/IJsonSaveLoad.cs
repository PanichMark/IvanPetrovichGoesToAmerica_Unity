using System.Collections;

public interface IJsonSaveLoad
{
	IEnumerator SaveJsonData(JsonSavefile data);
	IEnumerator LoadJsonData(JsonSavefile data);
}