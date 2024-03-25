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
        public static bool DatabaseConnect<T>(this T item, string dbFile, Func<SQLiteConnection, T, int> dbAction)
        {
            using (SQLiteConnection conn = new (dbFile))
            {
                conn.CreateTable<T>();
                int rows = dbAction(conn, item);
                return rows > 0;
            }
        }

        public static bool Insert<T>(this T item, string dbFile)
            => DatabaseConnect(item, dbFile, (c, item) => c.Insert(item));

        public static bool Update<T>(this T item, string dbFile)
            => DatabaseConnect(item, dbFile, (c, item) => c.Update(item));

        public static bool Delete<T>(this T item, string dbFile)
            => DatabaseConnect(item, dbFile, (c, item) => c.Delete(item));

        public static List<T> Read<T>(this string dbFile) where T : new() //T has a paramterless constructor
        {
            using (SQLiteConnection conn = new (dbFile))
            {
                conn.CreateTable<T>();
                return conn.Table<T>().ToList();
            }
        }

        public static void SaveItems<T>(this IEnumerable<T> itemsToSave, string dbFile, Func<T, bool> itemsFilter, Func<T, string> itemsTag)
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

        public static void SaveItem<T>(this T itemToSave, string dbFile, Func<T, bool> itemsFilter)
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

    public enum InventoryStorageVersion
    {
        VersionOne = 1,
        VersionTwo = 2,
    }
}
