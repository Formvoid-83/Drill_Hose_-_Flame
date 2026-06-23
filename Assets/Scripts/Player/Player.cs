using System;
using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
     [SerializeField] private InputManager_SO inputManager;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float interactionRadius;
    [SerializeField] private LayerMask detectionLayer;
    [SerializeField] private LayerMask interactablesLayer;
    private Animator anim;
    private SpriteRenderer spriteRen;
    Collider2D forwardCollider;
    private Vector3 destinyPoint;
    private Vector3 interactionPoint;
    private Vector3 lastInput;
    private float xMovement;
    private float yMovement;
    private bool movement;

    void OnEnable()
    {
        inputManager.OnMove += Mover;
        inputManager.OnJump += Interact;
    }

    private void Interact()
    {
        Collider2D possibleItem = checkForItems();
        if (possibleItem)
        {
            //possibleItem.gameObject.GetComponent<Item>().Interact();
        }
    }

    void OnDisable()
    {
        inputManager.OnMove -= Mover;
        inputManager.OnJump -= Interact;
    }

    private void Mover(Vector2 vector)
    {
        if(vector.y == 0)
            xMovement = vector.x;
        if(vector.x == 0)
            yMovement = vector.y;
        
        if (!movement && (xMovement !=0 || yMovement!=0))
        {
            lastInput = new Vector3(xMovement, yMovement,0f);
            destinyPoint = transform.position + lastInput;
            interactionPoint = destinyPoint;
            forwardCollider = checkFront();
            if(!forwardCollider)
                StartCoroutine(Move());
            FlipSprite();
            AnimateWalk();
        }
        else
            anim.SetBool("Walking", false);
    }

    private void AnimateWalk()
    {
        if(xMovement != 0 || yMovement != 0)
        {
            anim.SetBool("Walking", true);
            anim.SetFloat("InputH", xMovement);
            anim.SetFloat("InputV", yMovement);
        }else
            anim.SetBool("Walking", false);

    }

    private void FlipSprite()
    {
        if(xMovement < 0f)
            spriteRen.flipX = true;
        else
            spriteRen.flipX = false;
    }

    IEnumerator Move()
    {
        movement = true;

        while(transform.position != destinyPoint)
        {
            transform.position=Vector3.MoveTowards(transform.position, destinyPoint, moveSpeed * Time.deltaTime);
            yield return null;
        }
        interactionPoint = transform.position + lastInput;
        movement = false;
    }
    private Collider2D checkFront()
    {
        return Physics2D.OverlapCircle(interactionPoint, interactionRadius, detectionLayer);
    }
    private Collider2D checkForItems()
    {
        return Physics2D.OverlapCircle(interactionPoint, interactionRadius, interactablesLayer);
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(interactionPoint, interactionRadius);
    }

    void Start()
    {
        movement = false;
        anim = gameObject.GetComponent<Animator>();
        spriteRen = gameObject.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        
    }
}
