using TMPro;
using UnityEngine;
using System.Collections;
public class dialogue_3 : MonoBehaviour
{
public TextMeshProUGUI dialogueText;
public string[] dialogues =
{
"Why is John?",
"There is no John",
"Do not fear of John"
};
// Start is called once before the first execution of Update after the
// MonoBehaviour is created
void Start()
{
}
// Update is called once per frame
void Update()
{
}
void OnTriggerEnter2D(Collider2D other)
{
if (other.CompareTag("Player"))
{
StartCoroutine(ShowDialogue());
}
}
IEnumerator ShowDialogue()
{
for (int i = 0; i < dialogues.Length; i++)
{
dialogueText.text = dialogues[i];
//dialogueText.text = dialogues[0];
//dialogueText.text = "Why is John?";
//second time
//dialogueText.text = dialogues[1];
//dialogueText.text = "There is no John";
//third time
//dialogueText.text = dialogues[2];
//dialogueText.text = "Do not fear of John";
yield return new WaitForSeconds(3f);
}
dialogueText.text = "";
}
}