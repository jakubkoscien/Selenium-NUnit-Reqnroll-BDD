using System;
using Reqnroll;

namespace SauceDemoTesting
{
    [Binding]
    public class InventoryAndCartOperationsSteps
    {
        [When("User adds {string} to the cart")]
        public void WhenUserAddsToTheCart(string p0)
        {
            throw new PendingStepException();
        }

        [Then("User should see the cart icon with a count of {int}")]
        public void ThenUserShouldSeeTheCartIconWithACountOf(int p0)
        {
            throw new PendingStepException();
        }

        [Then("User should see remove button for {string}")]
        public void ThenUserShouldSeeRemoveButtonFor(string p0)
        {
            throw new PendingStepException();
        }

        [Given("User has added {string} to the cart")]
        public void GivenUserHasAddedToTheCart(string p0)
        {
            throw new PendingStepException();
        }

        [When("User removes {string} from the cart by clicking the remove button")]
        public void WhenUserRemovesFromTheCartByClickingTheRemoveButton(string p0)
        {
            throw new PendingStepException();
        }

        [Then("User should see Add to Cart button for {string}")]
        public void ThenUserShouldSeeAddToCartButtonFor(string p0)
        {
            throw new PendingStepException();
        }
    }
}
