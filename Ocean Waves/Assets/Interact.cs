using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
// Written and Annotated By Madeline Radion, Sources drawn from Unity Docs, and Unity Forums
public class Interact : MonoBehaviour
{
    GameObject Player;

    GameObject hitbox;
    public GameObject interact;
    public UnityEvent stuff;
    public bool Goneaftertalk;
    public GameObject dialogueBox;
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    public bool Dostuffaftertalk;

    //Publics create fields in inspector window to connect scene elements.
    //DialogueBox Connects to the Box That should have been made in canvas
    // Text component Connects to textmeshpro


    private bool triggeractive = false;
    private bool dialogueactive = false;
    private int index;
    public void OnTriggerEnter(Collider other)
    {
        //Create A main Function for whenever a player enters a Box

        if (other.CompareTag("Player"))
        {
            Debug.Log("Trigger entered by: " + other.name);
            //Tags are what unity uses to idenity other objects. 
            //In games like mario all the enemies will have a tag labeled "Enemy"
            //That would have a segment like this that ends the game on touch
            Player = other.gameObject;
            interact.SetActive(true);
            triggeractive = true;
        }
    }
    public void OnTriggerExit(Collider other)
    //On trigger exit and Enter are basekit
    {

        //As above, so below, this time on exit
        if (other.CompareTag("Player"))
        {
            Debug.Log("Trigger exited by: " + other.name);
            interact.SetActive(false);
            triggeractive = false;
            Player = null;
        }
        //Another thing to note, either the player or the interaction must have A rigidbody.
    }

    void Start()
    {
        dialogueBox.SetActive(false);
        //This Text component is extremely important, as it clears the cache for the Dialogue(Elaborated below) if you don't do this your Dialogue box will spit out gibberish
        textComponent.text = string.Empty;
    }

    // Update is called once per frame
    void Update()
    {
        if (triggeractive && !dialogueactive && Input.GetKeyDown(KeyCode.E))
        //Translation: If triggeractive is true And Dialogactive is not true, and E is pressed then{
        {
            textComponent.text = string.Empty;
            Debug.Log("This is working as intended");
            StartDialogue();
            // Line 81
            return;
            // This ends the update function so that the E to progress dialogue doesn't trigger on itself
        }

        if (!dialogueactive) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (textComponent.text == lines[index])
            {
                NextLine(); //Line 99
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    public void StartDialogue()
    {
        dialogueBox.SetActive(true);
        index = 0;
        dialogueactive = true;
        TogglePlayerMovement(false);
        StartCoroutine(TypeLine());

    }

    IEnumerator TypeLine()
    {
        //this is a form of loop that is a time based for loop. 
        textComponent.text = string.Empty;
        foreach (char c in lines[index].ToCharArray()) //Runs through each character in the line
        {

            textComponent.text += c; //Adds text to Textmesh
            yield return new WaitForSeconds(textSpeed);//time between each letter
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            StartCoroutine(TypeLine());
        }
        else
        {
            TogglePlayerMovement(true);

            dialogueactive = false;
            textComponent.text = string.Empty;
            dialogueactive = false;
            textComponent.text = string.Empty;
            if (Dostuffaftertalk)
            {
                stuff.Invoke();
            }
            if (Goneaftertalk)
            {
                Destroy(transform.parent.gameObject);

                dialogueBox.SetActive(false);
                interact.SetActive(false);


            }
            //This makes the object disappear

        }
    }
    void TogglePlayerMovement(bool canMove)
    {
        var movementScript = Player.GetComponent<Controller>();
        if (movementScript != null)
        {
            movementScript.enabled = canMove;
        }
        Rigidbody rb = Player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (!canMove)
            {
                // FREEZING
                rb.velocity = Vector3.zero;        // Kill all momentum immediately
                rb.angularVelocity = Vector3.zero; // Stop spinning
                rb.isKinematic = true;             // PAUSE PHYSICS (This prevents the launch)
            }
            else
            {
                // UNFREEZING
                rb.isKinematic = false;            // Turn physics back on so gravity works
            }
        }
    }
}


