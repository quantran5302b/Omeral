using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField]public int checkpointID;
    [SerializeField]public bool isCompleted = false;
    private CheckpointManager manager;

    private CheckpointCtrl checkpointCtrl;
    [SerializeField] private GameObject xUI;
    private void Start()
    {
        checkpointCtrl = GetComponentInParent<CheckpointCtrl>();
    }
    public void SetManager(CheckpointManager cpManager)
    {
        manager = cpManager;
    }
    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    // Kiểm tra xem đối tượng va chạm có phải là quả bóng (có Tag "Player") không
    //    if (collision.gameObject.CompareTag("Ball"))
    //    {
    //        // Chỉ xử lý nếu chưa hoàn thành
    //        Debug.Log("Checkpoint triggered by Ball.");
    //        if (!isCompleted)
    //        {
    //            isCompleted = true;
    //            Debug.Log($"Checkpoint {checkpointID + 1} đã hoàn thành!");
    //            if (manager != null)
    //            {
    //                // Thông báo cho Manager kiểm tra điều kiện thắng
    //                manager.CheckWinCondition();
    //            }
    //            // (Tùy chọn) Vô hiệu hóa/ẩn collider để tránh va chạm lần nữa
    //            // GetComponent<Collider>().enabled = false;
    //            // Nếu muốn vật thể biến mất: gameObject.SetActive(false); 
    //        }
    //    }
    //}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            if (!CheckColor(collision))
            {
                    Instantiate(xUI, transform.parent.position,
                Quaternion.identity);
            }
            if (CheckColor(collision)) {
                checkpointCtrl.RotateObject.BoostRotate();
                AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_vao);
                if (!isCompleted)
                {
                isCompleted = true;
                if (manager != null)
                {
                    checkpointCtrl.RotateObject.BoostRotate();
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_vao);
                    manager.CheckWinCondition();
                }
            }
                CancelInvoke("ResetCheckPoint");
                Invoke("ResetCheckPoint", 3f);
            }
            
        }

    }
    private void ResetCheckPoint()
    {
        isCompleted = false;
        manager.CheckWinCondition();
    }
    private bool CheckColor(Collider2D collision)
    {
        BallCtrl ballCtrl = collision.GetComponentInParent<BallCtrl>();
        ColorType color = ballCtrl.ColorCtrl.GetWallColor();
        if(color == checkpointCtrl.ColorCtrl.GetWallColor())
        {
            Debug.Log("trung");
            return true;

        }
        Debug.Log("khong trung");
        return false;
    }
  
}