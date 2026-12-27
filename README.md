# 1151VR-HW8-412262448-YCH

1.	專案截圖 

  <img width="908" height="511" alt="image" src="https://github.com/user-attachments/assets/539f5740-9361-4594-94cf-bc07bac0084f" />

 
2.	github 連結 

https://github.com/Yen-Chen-Huang/1151VR-HW8-412262448-YCH
 

3.	youtube 連結 

https://youtu.be/HJGK4WgYxRI


4.	說明製作流程和相關操作 

•	建 2D 專案 

•	丟腳色素材（cat_walk1 ~ cat_walk3 等），掛 Collider2D、Rigidbody2D、Animator 

•	寫 PlayerController，做左右移動＋翻面、空白鍵 AddForce 跳躍、用 Y 速度或地面偵測防連跳 

•	擺雲、背景跟終點旗，旗子勾 Is Trigger、Tag 設 Finish 

•	把雲做成prefab

•	Main Camera 掛 CameraFollow，Target 角色

•	建 ClearScene，Build Settings 把 ClearScene 加進去；踩旗子切場景、掉出畫面重開主場景

•	 建立待機、走路與跳躍動畫：使用 cat_walk1～cat_walk3 製作走路動畫，使用 cat_jump1～cat_jump3 製作跳躍動畫

•	建立 Animator Controller，加入 isMoving 與 isJumping Bool 參數，設定待機、走路與跳躍狀態及切換條件 

•	將跳躍動畫片段的 Loop Time 關閉，避免跳躍動畫持續重播
