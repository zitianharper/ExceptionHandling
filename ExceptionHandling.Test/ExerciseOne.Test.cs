using Microsoft.VisualStudio.TestPlatform.Utilities;
using Shouldly;

namespace ExceptionHandling.Test
{
    public class Tests
    {
     
        [Test]
        public void GetsUserInput()
        {
            ExerciseOne exerciseOne = new ExerciseOne();
            //arrange

            //act

            //assert
            output.ShouldBe("Please enter one number");
        }
    }
}