using System;
using System.Collections.Generic;
using System.Text;

namespace MathLearningSystem.Models
{
    /// <summary>
    /// 儲存學生單次座標象限練習的作答紀錄
    /// </summary>
    public class CoordinateAnswerRecord
    {
        public int AttemptNumber { get; set; }  // 取得或設定本次作答的順序
        public string ActivityType { get; set; } = string.Empty; // 取得或設定本次作答所屬的學習活動 
        public int QuestionQuadrant { get; set; }   // 取得或設定題目指定的象限
        public int QuestionX { get; set; }  // 取得或設定題目要求的X座標
        public int QuestionY { get; set; }  // 取得或設定題目要求的Y座標
        public int SelectedX { get; set; }  // 取得或設定學生選取的X座標
        public int SelectedY { get; set; }  // 取得或設定學生選取的Y座標
        public int SelectedQuadrant { get; set; }   // 取得或設定學生選取座標所在的象限
        public bool IsCorrect { get; set; } // 取得或設定本次作答是否正確
        public string ErrorType { get; set; } = string.Empty;  // 取得或設定本次作答的錯誤類型
        public DateTime AnsweredAt { get; set; }    // 取得或設定本次作答的時間
    }
}
