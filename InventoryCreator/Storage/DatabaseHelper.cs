using CsvHelper.Expressions;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.Storage
{
    public static class DatabaseHelper
    {
        public static bool DatabaseConnect<T>(T item, string dbFile, Func<SQLiteConnection, T, int> dbAction)
        {
            using (SQLiteConnection conn = new (dbFile))
            {
                conn.CreateTable<T>();
                int rows = dbAction(conn, item);
                return rows > 0;
            }
        }

        public static bool Insert<T>(T item, string dbFile)
            => DatabaseConnect(item, dbFile, (c, item) => c.Insert(item));

        public static bool Update<T>(T item, string dbFile)
            => DatabaseConnect(item, dbFile, (c, item) => c.Update(item));

        public static bool Delete<T>(T item, string dbFile)
            => DatabaseConnect(item, dbFile, (c, item) => c.Delete(item));

        public static List<T> Read<T>(string dbFile) where T : new() //T has a paramterless constructor
        {
            using (SQLiteConnection conn = new (dbFile))
            {
                conn.CreateTable<T>();
                return conn.Table<T>().ToList();
            }
        }

        public static void SaveItems<T>(IEnumerable<T> itemsToSave, string dbFile, Func<T, bool> itemsFilter, Func<T, string> itemsTag)
            where T : RecordMarker, new()
        {
            Dictionary<string, T> itemsInStore = Read<T>(dbFile)
                                                .Where(itemsFilter)
                                                .ToDictionary(itemsTag);

            foreach (T itemToSave in itemsToSave)
            {
                if (itemsInStore.TryGetValue(itemsTag(itemToSave), out T? itemInStore))
                {
                    if (itemToSave != itemInStore) // Value comparison
                    {
                        Update(itemToSave, dbFile);
                    }
                }
                else
                {
                    Insert(itemToSave, dbFile);
                }
            }
        }

        public static void SaveItem<T>(T itemToSave, string dbFile, Func<T, bool> itemsFilter)
            where T : RecordMarker, new()
        {
            T? itemInStore = Read<T>(dbFile)
                            .Where(itemsFilter)
                            .FirstOrDefault();

            if (itemInStore is not null)
            {
                if (itemToSave != itemInStore) // Value comparison
                {
                    Update(itemToSave, dbFile);
                }
            }
            else
            {
                Insert(itemToSave, dbFile);
            }
        }
    }
}
