using System;
using System.IO;
namespace TrainingTrack8
{
    public sealed class SlotStore
    {
        private readonly string folder;
        private readonly float initialVolume;
        public string Folder { get { return folder; } }
        public SlotStore(string folder,float initialVolume)
        {
            if(string.IsNullOrWhiteSpace(folder)) throw new ArgumentException("Не задана папка.");
            this.folder=folder; this.initialVolume=initialVolume;
        }
        public string PathFor(int slot)
        { SaveRules.CheckSlot(slot); return Path.Combine(folder,"slot_"+(slot+1)+".json"); }
        public bool Exists(int slot) { return File.Exists(PathFor(slot)); }
        public SaveData Load(int slot)
        {
            // Отсутствующая копия и повреждённая копия — разные результаты.
            string path=PathFor(slot);
            if(!File.Exists(path)) return null;
            // Decode полностью проверяет данные, включая миграцию версии 1.
            return SaveCodec.Decode(File.ReadAllText(path),initialVolume);
        }
        public void Save(int slot,SaveData data)
        {
            // Проверка выполняется до записи: неверная копия не трогает файл.
            SaveData snapshot=SaveRules.Copy(data);
            // Дата записи меняется только в снимке, текущая игра не изменяется.
            snapshot.savedUtc=DateTime.UtcNow.ToString("o");

            string path=PathFor(slot);
            Directory.CreateDirectory(folder);
            string temporary=path+".tmp";
            File.WriteAllText(temporary,SaveCodec.Encode(snapshot));

            // Замена выполняется только после успешной записи временной копии.
            if(File.Exists(path)) File.Replace(temporary,path,null);
            else File.Move(temporary,path);
        }
        public void Delete(int slot)
        { string path=PathFor(slot); if(File.Exists(path)) File.Delete(path); }
    }
}
