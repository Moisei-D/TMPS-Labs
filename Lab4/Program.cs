using TMPSLabs.Lab4.Application;
using TMPSLabs.Lab4.Infrastructure;

var game = new GameFacade(
    new ConsoleGameInput(),
    new ConsoleGameOutput(),
    new SystemRandomGenerator());

game.Play();
