using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Игрушечная пантера.
/// </summary>
public class ToyPanther : IMeowable
{
    /// <summary>
    /// Издаёт игрушечное мяуканье.
    /// </summary>
    public void Meow() => Console.WriteLine
        ("Игрушечная пантера: мяу!");
}
