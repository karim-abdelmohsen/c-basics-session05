using System;
using System.Collections.Generic;
using System.Text;

namespace c_basics_session05

{
    #region Question(4)
            // Q4
    internal enum Genre
    {
        Fiction,      // 0
        NonFiction,   // 1
        Science       // 2
    }
    #endregion
    internal class Book
        {
            #region Question(1)
            // Q1 
            private string password = "secret";
        #endregion
        #region Question(2)
            // Q2
        internal int copiesInStock = 5;
        #endregion
        #region Question(3)
            // Q3
        public string Title;
        /* The Title field is a non-nullable string, 
         * but it has not been initialized with a value.
        */
        #endregion
        #region Question(4)
            // Q4
        public Genre Genre { get; set; }
        #endregion





    }

}