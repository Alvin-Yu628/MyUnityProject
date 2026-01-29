using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Pushing : MonoBehaviour
{
    private bool playerclose = false;
    private Rigidbody player2;
    private bool push_pressed = false;
    public float pushspeed = 10;
    private float pushtime = 10;
    private bool pushtrue = true;
    private IEnumerator timer;

    void Start()
    {
        timer = Pushcooldown();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerclose = true;
            player2 = other.rigidbody;
        }
    }
    void OnPush()
    {
        // Requires two conditions, one player being close and second being cooldown being over
        if (playerclose && pushtrue)
        {
            Vector3 pushForward = transform.forward;
            player2.AddForce(-pushForward * pushspeed, ForceMode.Impulse);
            playerclose = false;
            ItemDrop();
            StartCoroutine(timer);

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
                        if (itemActive.name == "Holding Hand") continue;

                        if (itemActive.activeSelf)
                        {
                            itemActive.SetActive(false);
                            GameObject clone = Instantiate(itemActive, child.position, child.rotation, GameObject.Find("Floor").transform);
                            clone.SetActive(true);
                            Rigidbody itemRB = clone.AddComponent(typeof(Rigidbody)) as Rigidbody;
                            itemRB.isKinematic = false;
                            itemRB.mass = 0;        
                        }
                    }
                }
            }
        }
    }


    //Push cooldown
    IEnumerator Pushcooldown()
    {
        pushtrue = false;
        yield return new WaitForSeconds(pushtime);
        pushtrue = true;

    }
}   
