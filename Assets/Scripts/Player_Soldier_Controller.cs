using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Player_Soldier_Controller : MonoBehaviour
{
    public string soldierName;
    Player_Soldier_Controller controller;
    int layermask = (1 << 11) | (1 << 13);
    Rigidbody rb;
    bool isWalking = false;
    Vector3 startWalkLoc;
    Vector3 progressWalkLoc;
    //Vector3 endWalkLoc;
    public float baseSize;
    //Vector3 checkBoxSize;
    public float mv = 1f;
    GameObject blueScreen;
    TextMeshProUGUI tmp;
    //XRGrabInteractable xrgb;
    GameObject plinth;
    Plinth_Controller plinthController;
    public bool isSelected = false;
    public bool allowMoving = false;
    //bool hasMoved = false;
    public bool allowShooting = false;
    //bool hasShot = false;
    //float capsuleRadius;
    LineRenderer lineRenderer;
    float walkHeight = 0.575f;
    Vector3 lineRendererPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //Originally tried using box or capsule casts but too much time was being spent to make it work so a linecast was used instead
        //Checkbox is defined by the capsule colliders radius
        //capsuleRadius = GetComponent<CapsuleCollider>().radius;
        //baseSize = transform.localScale.x;
        //checkBoxSize = new Vector3(baseSize/capsuleRadius, baseSize / capsuleRadius, baseSize / capsuleRadius);

        //Leftover from testing screens
        //blueScreen = GameObject.FindGameObjectWithTag("Blue_Screen");
        //Debug.Log(blueScreen.name);
        //tmp = blueScreen.GetComponent<TextMeshProUGUI>();
        controller = GetComponent<Player_Soldier_Controller>();
        plinth = GameObject.FindGameObjectWithTag("Plinth");
        if (plinth != null) plinthController = plinth.GetComponent<Plinth_Controller>();

        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.blue;
        lineRenderer.endColor = Color.blue;
        lineRenderer.startWidth = 0.005f;
        lineRenderer.endWidth = 0.005f;
        lineRenderer.positionCount = 2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        //If we end up below the board, teleport above it
        if (transform.position.y < 0.5) transform.position = new Vector3(transform.position.x, 1.25f, transform.position.z);
        // If we allow walking for this model from the Plinth,
        //Look in the direction that we are moving
        //Draw a line from our start position to our current position, line is placed slightly above the board
        if (isWalking)
        {
            progressWalkLoc = startWalkLoc;
            progressWalkLoc.y = transform.position.y;
            transform.rotation = Quaternion.LookRotation(transform.position - progressWalkLoc);

            lineRenderer.enabled = true;
            lineRendererPos = transform.position;
            lineRendererPos.y = walkHeight;
            lineRenderer.SetPosition(0, startWalkLoc);
            lineRenderer.SetPosition(1, lineRendererPos);
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }

    bool checkWalk(Vector3 endLoc)
    {
        return Physics.Linecast(transform.position, endLoc, layermask);
    }
    public void startWalk()
    {
        if (allowMoving)
        {
            isWalking = true;
            startWalkLoc = transform.position;
            startWalkLoc.y = walkHeight;
        }
    }
    //Don't do anything if we haven't set allowMoving to true from the Plinth,
    //Set lineRendererPos to the X Z coordinates where the model was, set the Y to slightly above the board.
    //Then linecast from the start position to the lineRendererPos
    //lineRendererPos is set in FixedUpdate()
    public void stopWalk()
    {
        if (allowMoving)
        {
            isWalking = false;
            //endWalkLoc = transform.position;
            //endWalkLoc.y = startWalkLoc.y;
            if (Physics.Linecast(startWalkLoc, lineRendererPos, layermask))
            {
                Debug.Log("Invalid movement.");
                transform.position = startWalkLoc;
                return;
            }
            if (Vector3.Distance(lineRendererPos, startWalkLoc) > mv)
            {
                Debug.Log("Not enough movement left.");
                transform.position = startWalkLoc;
                return;
            }
            else
            {
                mv = mv - Vector3.Distance(lineRendererPos, startWalkLoc);
                Debug.Log("Movement left: " + mv);
                lineRendererPos.y += 0.1f;
                transform.position = lineRendererPos;
            }
        }
    }

    //public void updateText()
    //{
    //    blueScreen.GetComponent<Blue_Screen_Controller>().updateText(mv.ToString());
    //}
    //Passes a reference to itself to the plinth
    public void passToPlinth()
    {
        plinthController.setSoldier(this.gameObject);
    }
}

