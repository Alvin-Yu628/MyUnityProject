using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class Pushing : MonoBehaviour
{

    public UnityEvent<string, string> onPickUp = new UnityEvent<string,string>();
    private bool playerclose = false;
    private Rigidbody player2;
    private bool push_pressed = false;
    public float pushspeed = 10;
    private float pushtime = 10;
    private bool pushtrue = true;
    private Transform object_transform;

    public UnityEvent<Vector3> beingPushed = new UnityEvent<Vector3>();

    private bool toolCollision = false;
    private GameObject? dropped_tool = null;
    private GameObject heldItem;

    private string[] ignoreList = { "Holding Hand", "UIAnchor", "Tpose", "Root_M" };

    [SerializeField] private Transform HoldingHand;
    private static float pickUpRange = 10.0f;
    [SerializeField] private LayerMask pickUpLayer;

    [SerializeField] private Animator animator;

    private IEnumerator timer;

    void Start()
    {
        beingPushed.AddListener((tf) =>
        {
            animator.SetTrigger("Fall");
            transform.rotation = Quaternion.Inverse(Quaternion.LookRotation(tf));
        });

        if (animator == null) animator = GetComponent<Animator>();
        timer = Pushcooldown();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Vector3 theirPosition = other.transform.position;
            Vector3 myPosition = transform.position;
            float distance = (theirPosition - myPosition).magnitude;
            if (distance < 50)
            {
                playerclose = true;
                player2 = other.rigidbody;
            }
        }

        if (other.gameObject.CompareTag("Coffee"))
        {
            toolCollision = true;
            dropped_tool = other.gameObject;
        } else
        {
            toolCollision = false;
            dropped_tool = null;
        }
    }
    public void OnPush()
    {
        Debug.Log("Push");

        // Requires two conditions, one player being close and second being cooldown being over
        if (playerclose && pushtrue)
        {
            animator.SetBool("Idle", false);
            animator.SetTrigger("Push");
            Vector3 pushForward = transform.forward;
            player2.AddForce(pushForward * pushspeed, ForceMode.Impulse);
            var pshed = player2.GetComponent<Pushing>();

            if (pshed != null)
            {
                pshed.beingPushed.Invoke(pushForward);
            }

            playerclose = false;
            ItemDrop();
            StartCoroutine(timer);

        }
    }

    public void OnInteract()
    {
        if (heldItem == null)
        {
            TryPickUp();
        } 
    }

    private void ItemDrop()
    {
        if (player2 != null)
        {
            foreach (Transform child in player2.transform)
            {
                if (child.parent.name == player2.name)
                { 
                    var itemActive = child.gameObject;
                    if (itemActive != null)
                    {

                        if (ignoreList.Contains(itemActive.name)) continue;

                        if (itemActive.activeSelf)
                        {
                            Debug.Log(itemActive.name);
                            itemActive.SetActive(false);

                            heldItem = null;

                            GameObject clone = Instantiate(itemActive, child.position, child.rotation, null);

                            Rigidbody itemRB = clone.AddComponent(typeof(Rigidbody)) as Rigidbody;
                            itemRB.isKinematic = false;
                            itemRB.useGravity = true;
                            itemRB.mass = 1;

                            BoxCollider collide = clone.AddComponent(typeof(BoxCollider)) as BoxCollider;

                            clone.SetActive(true);
                            clone.transform.position = HoldingHand.transform.position;
                            clone.transform.localScale = new Vector3(2,2,2);
                            clone.layer = LayerMask.NameToLayer("PickUp");
                        }
                    }
                }
            }
        }
    }

    private void TryPickUp()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, pickUpRange, pickUpLayer);

        GameObject closeObject = null;
        float closeDistance = Mathf.Infinity;

        if (colliders.Length > 0)
        {
            foreach (var collider in colliders)
            {
                var dist = (collider.transform.position - transform.position).sqrMagnitude;

                if (dist < closeDistance)
                {
                    closeDistance = dist;
                    closeObject = collider.gameObject;
                }
            }
        }

        if (closeObject != null)
        {
            PickUpItem(closeObject);
        }
    }

    void PickUpItem(GameObject obj)
    {
       Debug.Log(obj.name);
       heldItem = obj;

        foreach (Transform t in transform)
        {
            if (heldItem.name.Contains(t.name))
            {
                t.gameObject.SetActive(true);

                onPickUp.Invoke(gameObject.name, t.name);

                break;
            }
        }

        Destroy(heldItem);
    }

    //Push cooldown
    IEnumerator Pushcooldown()
    {
        pushtrue = false;
        yield return new WaitForSeconds(pushtime);
        pushtrue = true;
    }
}   
