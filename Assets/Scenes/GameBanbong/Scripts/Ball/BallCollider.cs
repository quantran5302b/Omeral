using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallCollider : MonoBehaviour
{
    private CircleCollider2D circleCollider;
    private BallMovement ballMovement;

    private BallCtrl ballCtrl;

    void Awake()
    {
        this.LoadBallCtrl();
        this.LoadBallMovement();
        this.LoadCollider();
    }
    private void LoadBallCtrl()
    {
        if (ballCtrl != null) return;
        this.ballCtrl = GetComponentInParent<BallCtrl>();
    }
    private void LoadBallMovement()
    {
        if (ballMovement != null) return;
        this.ballMovement = GetComponent<BallMovement>();   
    }
    private void LoadCollider()
    {
        if (circleCollider != null) return;
        this.circleCollider = GetComponent<CircleCollider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (ballMovement == null) return; 
        if (collision.gameObject.CompareTag("DragWall"))
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_Vacham);
                ContactPoint2D contact = collision.contacts[0];
                ballMovement.HandleWallHit(contact.normal, contact.point, circleCollider);
                this.Changcolor(collision);
            
        }
        if (collision.gameObject.CompareTag("SmallWall"))
        {
            //SmallWallCtrl smallWallCtrl = collision.gameObject.GetComponentInParent<SmallWallCtrl>();

            //if ((smallWallCtrl !=null))
            //{
            //    Color wallColor = smallWallCtrl.WallColor.GetWallColor();
            //    Color ballColor = ballCtrl.BallColor.GetWallColor();
            //    if(wallColor == ballColor)
            //    {
            //        ContactPoint2D contact = collision.contacts[0];
            //        ballMovement.HandleWallHit(contact.normal, contact.point, circleCollider);
            //    }
            //    else
            //    {
            //        Physics2D.IgnoreCollision(circleCollider, collision.collider, true);
            //    }
            //}

        }
        if (collision.gameObject.CompareTag("SlideWall"))
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_Vacham);
            SlideWallCtrl wallCtrl = collision.gameObject.GetComponentInParent<SlideWallCtrl>();

            if (wallCtrl.WallMovement.IsMoving)
            {
                ballCtrl.BallMovement.HandleFinishHit();
            }
            else
            {
                ContactPoint2D contact = collision.contacts[0];
                ballMovement.HandleWallHit(contact.normal, contact.point, circleCollider);
            }
             
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("SmallWall"))
        {

            Physics2D.IgnoreCollision(circleCollider, collision.collider, false);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
        {
            ballMovement.HandleFinishHit();
        }
        if (collision.gameObject.CompareTag("DragWall"))
        {
            ballMovement.HandleFinishHit();
        }


    }
    private void Changcolor(Collision2D collision)
    {
        DragWallCtrl dragWallCtrl = collision.gameObject.GetComponentInParent<DragWallCtrl>();
        if (dragWallCtrl != null)
        {
            //Color wallColor = dragWallCtrl.WallColor.GetWallColor();
            ColorType color = dragWallCtrl.ColorCtrl.GetWallColor();
            if (color == ColorType.White)
            {
                return;
            }
            else
            {
                //ballCtrl.BallColor.SetColor(wallColor);
                ballCtrl.ColorCtrl.SetColor(color);
            }
        }
        else
        {
            Debug.LogWarning("dragWallCtrl null");
        }
    }
}

