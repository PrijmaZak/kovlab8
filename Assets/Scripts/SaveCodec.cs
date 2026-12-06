using System;
using UnityEngine;
namespace TrainingTrack8
{
    public static class SaveCodec
    {
        public static SaveData Decode(string text,float initialVolume)
        {
            if(string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустое сохранение.");
            string trimmed=text.Trim();
            if(!trimmed.StartsWith("{") || !trimmed.EndsWith("}")) throw new ArgumentException("Ожидался объект сохранения.");
            SaveHeader header=JsonUtility.FromJson<SaveHeader>(text);
            if(header==null || header.version<1) throw new ArgumentException("Не указана поддерживаемая версия.");
            SaveData candidate;
            if(header.version==1) candidate=MigrateV1(JsonUtility.FromJson<SaveV1>(text),initialVolume);
            else if(header.version==SaveRules.CurrentVersion) candidate=JsonUtility.FromJson<SaveData>(text);
            else throw new ArgumentException("Сохранение создано более новой версией приложения.");
            SaveRules.Validate(candidate); return candidate;
        }
        public static SaveData MigrateV1(SaveV1 old,float initialVolume)
        {
            // Миграция версии 1: старые поля переносятся, новые получают значения по умолчанию.
            if(old==null) throw new ArgumentException("Старая копия отсутствует.");
            if(old.version!=1) throw new ArgumentException("Ожидалась версия 1.");

            var candidate=new SaveData
            {
                version=SaveRules.CurrentVersion,
                // Доступный уровень проверяется по тем же правилам, что и у новой версии.
                unlocked=old.unlocked,
                bestTimes=new[]{NormalizeBest(old.bestLevel1),NormalizeBest(old.bestLevel2)},
                volume=initialVolume,
                effects=true,
                totalFinishes=0,
                savedUtc=""
            };
            SaveRules.Validate(candidate);
            return candidate;
        }
        private static float NormalizeBest(float value)
        {
            // Нулевой рекорд означает отсутствие результата; нечисло недопустимо.
            if(!SaveRules.Finite(value)) throw new ArgumentException("Некорректное старое время рекорда.");
            if(value<0) throw new ArgumentException("Отрицательное старое время рекорда.");
            return value;
        }
        public static string Encode(SaveData data)
        { SaveRules.Validate(data); return JsonUtility.ToJson(data,true); }
    }
}
