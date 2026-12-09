*** Settings ***
Library           Browser

*** Variables ***
${URL}            http://localhost:5133

*** Keywords ***
Remove added reference
    Click          text=Delete
    Close Browser

*** Test Cases ***
Pääsivu sivu aukeaa
    New Browser       chromium    headless=True
    New Page          ${URL}
    Get Text    body    contains    Hello, Test
    [Teardown]        Close Browser

Import from DOI
    New Browser       chromium    headless=True
    New Page          ${URL}
    Type Text    id=doi-input    https://doi.org/10.1016/j.jss.2023.111629
    Click        id=doi-submit
    Sleep    2
    Get Text    body    contains    Automatically generating test cases for safety-critical software via symbolic execution.

    [Teardown]        Remove added reference

Import from ReferenceForm
    New Browser       chromium    headless=True
    New Page          ${URL}
    Type Text    id=title    Test book
    Select Options By    id=type-select    value    book
    Type Text    id=key    testbook
    Type Text    id=authorName    Test author
    Click        id=authorBtn
    Click        id=referenceFormSubmit
    Sleep    5
    Get Text    body    contains    Test

    [Teardown]        Remove added reference