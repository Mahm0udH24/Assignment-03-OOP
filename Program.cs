namespace Assignment_03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /* 
             a) Composition: This is a strong "whole-part" relationship where the parts (Departments) cannot exist without the whole (University). 

             b) Association: This represents a general relationship where two independent objects interact. 

             c) Inheritance: This is an "is-a" relationship. A Dog is a specific type of Animal, inheriting its attributes and behaviors.

             d) Aggregation: This is a "has-a" or "part-of" relationship where the parts (Players) can exist independently of the whole (Team).

             e) Dependency: This is the weakest relationship where one class "uses" another temporarily. 

             */
            #endregion


            #region Q2
            /*
            A)  Yes, a child class in a different assembly can access a protected field of its parent.

            B) Protected internal : The member is accessible to any class in the same assembly or to any derived class in a different assembly.

               Private protected : The member is accessible only to derived classes that are also in the same assembly.

            C) Applied to a Class: It prevents any other class from inheriting from it. For example, if class B is sealed, you cannot write class C : B.

               Applied to a Method: It is used on a method that is overriding a base method. It prevents further derived classes from overriding that specific method again.

            D) Yes, a sealed class can have a constructor. However, since the class cannot be inherited, the constructor can only be used to create instances of that class directly, and it cannot be called from a derived class.
               Why: Being sealed only means the class cannot be a parent; it does not mean the class is incomplete.

          */

            #endregion


        }
    }
    }