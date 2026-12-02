using UnityEngine;

[CreateAssetMenu(fileName = "NPCphrasesDataAutomaton", menuName = "NPC/NPCphrasesDataTypes/Automaton")]
public class NPCphrasesDataAutomaton : ScriptableObject
{
	public NPCphrasesData PhrasesDefault;
	public NPCphrasesData PhrasesGreeting;
	public NPCphrasesData PhrasesPurchase;
}