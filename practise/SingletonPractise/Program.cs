// this is thread safe double check implementatio of singleton design pattern

using System;

namespace SingletonPattern;

public sealed class SingletonClass {
    private static SingletonClass _instance = null;

    private SingletonClass(){}

    private static readonly object InstanceLock = new object();

    public static SingletonClass GetInstace(){
        if(_instance == null){
           lock(InstanceLock){
              if(_instance == null){
                _instance = new SingletonClass();
                Console.WriteLine("New instance created");
              }
           }
        }
        Console.WriteLine("Existing instance returned");
        return _instance;
    }
}


public class Program {
    public static void Main() {
        SingletonClass test1 = SingletonClass.GetInstace();
        SingletonClass test2 = SingletonClass.GetInstace();
    }
}