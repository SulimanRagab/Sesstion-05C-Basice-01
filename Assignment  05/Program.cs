using Assignment__05;
using Microsoft.VisualBasic;
using System.Drawing;

#region Q01
//Requirements
// Add a private string password = "secret"; field to a Book class. Try to print it from Main
//(outside the class). What happens, and why?
//Book book = new Book();

//Console.WriteLine(book.password);
//مينفعش book.password تطبع لان  هيا private ف class Book  ولأن private بتمنع اي محاوله للوصول لها من خارج الكلاس ف مينفعش تطبع ف Main() 
#endregion

#region Q02
//Requirements
//Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?Why
//Console.WriteLine(book.copiesInStock);
// ايوه يتم طباعة book.copiesInStock ف ال Main()  عادي لأن internal يقدر اي جزء ف نفس  المشروع يوصله  زي ف مشروعي اي ملف  جوا Assignment05 يقدر يوصل لل internal بخلاف لو عملت Class Librry ال Class Librry مش هيقدر يوصل لل internal الموجوده ف مشروع اللي اسمه "Assignment 05" 
#endregion

#region Q03
//Requirements
//Add a public string Title; field to Book. Set it and print it from Main
//book.Title = "C# Basics";
//Console.WriteLine(book.Title);
#endregion

#region Q04
//Requirements
//Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
//assign it Genre.Science, and print it
//book.Genre = Genre.Science;
//Console.WriteLine(book.Genre);
#endregion

#region Q05
//Requirements
//Using the Genre enum above, print the underlying int value of
//Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
//Console.WriteLine((int)Genre.Fiction);
//Console.WriteLine((int)Genre.NonFiction);
//Console.WriteLine((int)Genre.Science);
#endregion

#region Q06
////Requirements
////Given int genreNumber = 1;, cast it into a Genre value and print the result.
//int genreNumber = 1;
//Genre genre = (Genre)genreNumber;
////Console.WriteLine(genre); // NonFiction 
#endregion

#region Q07
////Requirements
////Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
//string EnumToString = Genre.Fiction.ToString();
//Console.WriteLine(EnumToString);
#endregion

#region Q08
////Requirements
//Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
//print the result.
//string genreText = "Science";
//Genre genreEnum = Enum.Parse<Genre>(genreText);
//Console.WriteLine(genreEnum);
#endregion

#region Q09
////Requirements
//Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
//attempt the conversion.Print "Unknown genre" if it fails.
//string genreText = "Mystery";
//bool isparsed = Enum.TryParse<Genre>(genreText,out Genre genreEnum);
//if (!isparsed || !Enum.IsDefined(genreEnum))
//{
//    Console.WriteLine("Unknown genre");
//}
//else
//{
//    Console.WriteLine(genreEnum);
//}
// استخدمت Enum.IsDefined() هنا علشان لو المستخدم دخل رقم مش موجود 
#endregion