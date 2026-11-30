// Set up new order page functionality
$(document).ready(function () {

    // Initially hidden items
    let hiddenItems = [];
    let hearingCheckbox = $("#Item_IsHearingScheduled");
    if (!hearingCheckbox.is(":checked")) {
        hiddenItems.push('#public-hearing-details');
    }

    let proposedRadio = $("#CreateAs-Proposed");
    if (proposedRadio.is(":checked")) {
        hiddenItems.push('#executed-fieldset', '#executed-published');
    } else {
        hiddenItems.push('#proposed-fieldset', '#proposed-published');
    }

    hideItemsByIds(hiddenItems);

    // Public hearing checkbox listener
    hearingCheckbox.change(function () {
        if (this.checked) {
            showItem("#public-hearing-details");
            enableItemsByClass(".hearing-item");
        } else {
            hideItem("#public-hearing-details");
            disableItemsByClass(".hearing-item");
        }
    });

    // Enforcement type radio buttons listener
    $("input[name='Item.CreateAs']").change(function () {
        if (this.value === "Proposed") {
            switchItems("#executed-fieldset", "#proposed-fieldset");
            switchItems("#executed-published", "#proposed-published");
            enableItemsByClass(".proposed-item");
            disableItemsByClass(".executed-item");
        } else {
            switchItems("#proposed-fieldset", "#executed-fieldset");
            switchItems("#proposed-published", "#executed-published");
            enableItemsByClass(".executed-item");
            disableItemsByClass(".proposed-item");
        }
    });

    // Publication status select listener
    $("#Item_Progress").change(function () {
        if ($(this).find(":selected").text() === "Draft") {
            hideItem("#publication-date");
        } else {
            showItem("#publication-date");
        }
    });

    // Functions

    function showItem(item) {
        return $(item).slideDown(400);
    }

    function hideItem(item) {
        return $(item).slideUp(400);
    }

    function switchItems(hideItem, showItem) {
        return $(hideItem).slideUp(400, function () {
            return $(showItem).slideDown(400);
        });
    }

    function hideItemsByIds(ids) {
        $(ids.join()).each(function (i, item) {
            return $(item).hide();
        });
    }

    function enableItemsByClass(c) {
        $(c).each(function (i, item) {
            return $(item).removeAttr('disabled');
        });
    }

    function disableItemsByClass(c) {
        $(c).each(function (i, item) {
            return $(item).attr('disabled', 'disabled');
        });
    }
});
