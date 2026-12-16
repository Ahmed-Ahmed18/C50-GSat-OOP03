class Progarm 
{
    static void main(String[] args)
    {
        #region Part1

        #region Question1

        // a) What is the difference between Method Overloading and Method Overriding?

        // answer:
        // method overloading is defining multiple methods with same Name but diffrent different parameters (number, type, or order).
        // method overriding is redefining methode in  child class that may have Same implemetation + extra implementation
        // or have different implemetation , uses virtual in the parent class and override in the child class. 


        //b) What is the difference between Static Binding and Dynamic Binding?

        // answer:
        // static binding [new] => call function based on refrence not object,The function implemented with keyword (new).
        // dynamic binding [override] => call function based on object not refrence , the function is virtual and overrided with anthor
        // child class .

        #endregion

        #region Question2

        //a) What is the purpose of the sealed keyword when applied to a class?

        // answer:
        // sealed Make class prevent class being inherted by anthor.


        //b) What is the difference between a sealed class and a sealed method?

        // answer:
        // sealed Make class prevent class being inherted by anthor.
        // sealed method Prevent method from being overridden again in child classes.

        //c) Can a sealed method be overridden? Why?

        // answer:
        // No,sealed method cannot be overridden
        // because the sealed keyword prevent child classes from changing its implementation by overriding.
        #endregion

        #endregion
    }
}
