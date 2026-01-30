using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class FileHandler {
    // using a generic function allows it to work with any data type
    public static void SaveToJSONFile<T>(List<T> listToSave, string filename) {
        Debug.Log(GetFilePath(filename));
        string content = JsonHelper.ToJson<T>(listToSave.ToArray());
        WriteFile(GetFilePath(filename), content);
    }

    public static List<T> ReadFromJSONFile<T>(string filename) {
        string content = ReadFile(GetFilePath(filename));

        // return empty list if content is empty 
        if(string.IsNullOrEmpty(content) || content == "{}") {
            return new List<T>();
        }

        List<T> res = JsonHelper.FromJson<T>(content).ToList();
        return res;
    }

    private static string GetFilePath(string filename) {
        // retutn full file path including the filename
        return Application.persistentDataPath + "/" + filename;
    }

    private static void WriteFile(string filePath, string content) {
        // the FileStream class is used for reading and writing files
        // a new file will be created, or if the file already exists, overwritten
        FileStream fileStream = new FileStream(filePath, FileMode.Create);

        // writer object will disposed of after use
        using(StreamWriter writer = new StreamWriter(fileStream)) { 
            writer.Write(content); 
        }
    }

    private static string ReadFile(string filePath) {
       // if the passed in file exists, read its content as a string
        if(File.Exists(filePath)) {
            using(StreamReader reader = new StreamReader(filePath)) {
                string content = reader.ReadToEnd();
                return content;
            }
        }
        // return empty string if it does not exist
        return "";
    }
}

/* 
 * Unity provides the JsonUtility class which provides functions for converting between objects and JSON format
 * This class does not support arrays, so this helper class makes it possible
 * CREDIT: https://stackoverflow.com/questions/36239705/serialize-and-deserialize-json-and-json-array-in-unity
 * 
 * It takes a generic array and wraps it in an array called "Items"
 * This wrapped array is passed to the original JasonUtility "ToJason" function
 */
public static class JsonHelper {
    public static T[] FromJson<T>(string json) {
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(json);
        return wrapper.Items;
    }

    public static string ToJson<T>(T[] array) {
        Wrapper<T> wrapper = new Wrapper<T>();
        wrapper.Items = array;
        return JsonUtility.ToJson(wrapper);
    }

    public static string ToJson<T>(T[] array, bool prettyPrint) {
        Wrapper<T> wrapper = new Wrapper<T>();
        wrapper.Items = array;
        return JsonUtility.ToJson(wrapper, prettyPrint);
    }

    [Serializable]
    private class Wrapper<T> {
        public T[] Items;
    }
}