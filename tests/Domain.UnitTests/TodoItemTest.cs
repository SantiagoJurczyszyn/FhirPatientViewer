using System.Security.Cryptography.X509Certificates;
using FhirPatientViewer.Domain.Entities;
using FhirPatientViewer.Domain.Events;
using NUnit.Framework;


namespace FhirPatientViewer.Domain.UnitTests;

public class TodoItemTest
{
    [Test]
     public void Done_PasaDeFalseATrue_AgregaEventoDeCompletado()
    {      
            TodoItem todoItem = new TodoItem();

            todoItem.Done = true;
           
            Assert.That(todoItem.DomainEvents, Has.Count.EqualTo(1));
            Assert.That(todoItem.DomainEvents.First(), Is.TypeOf<TodoItemCompletedEvent>());
    }

    [Test]
     public void Done_AsignarTrueDosVeces_AgregaUnSoloEvento()
    {      
            TodoItem todoItem = new TodoItem();

            todoItem.Done = true;
            todoItem.Done = true;
           
         Assert.That(todoItem.DomainEvents, Has.Count.EqualTo(1));           
    }

    [Test]
     public void Done_AsignarFalse_NoAgregaEventos()
    {      
            TodoItem todoItem = new TodoItem();

            todoItem.Done = false;
           
          Assert.That(todoItem.DomainEvents, Has.Count.EqualTo(0));
          Assert.That(todoItem.Done, Is.EqualTo(false));
    }
}