using MathLearningSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MathLearningSystem.Services
{
    /// <summary>
    /// 管理學生的座標練習作答紀錄
    /// </summary>
    public static class CoordinateAnswerService
    {
        private static readonly List<CoordinateAnswerRecord> _records = new List<CoordinateAnswerRecord>(); // 儲存所有座標練習作答紀錄

        /// <summary>
        /// 取得目前所有座標練習作答紀錄
        /// </summary>
        public static IReadOnlyList<CoordinateAnswerRecord> Records
        {
            get { return _records.AsReadOnly(); }
        }
        /// <summary>
        /// 新增一筆座標練習作答紀錄
        /// </summary>
        /// <param name="record">要新增的作答紀錄</param>
        public static void AddRecord(CoordinateAnswerRecord record)
        {
            if(record == null)
            {
                return;
            }
            _records.Add(record);
        }
        /// <summary>
        /// 依照學習活動類型取得作答紀錄
        /// </summary>
        /// <param name="activityType">學習活動類型</param>
        /// <returns>符合指定活動類型的作答紀錄集合</returns>
        public static IReadOnlyList<CoordinateAnswerRecord> GetRecordsByActivity(string activityType)
        {
            return _records.Where(record => record.ActivityType == activityType).ToList().AsReadOnly();
        }

        /// <summary>
        /// 清除目前所有學生座標練習作答紀錄
        /// </summary>
        public static void ClearRecords()
        {
            _records.Clear();
        }
    }
}
