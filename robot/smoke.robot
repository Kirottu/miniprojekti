*** Settings ***
Library           RequestsLibrary
Library           Collections

*** Test Cases ***
Sovellus Vastaa Paikallisesti
    Create Session    app    http://localhost:5133    verify=False
    ${resp}=          GET On Session    app    /    expected_status=any
    Should Be True    ${resp.status_code} < 500

Kayttaja Ohjataan Kirjautumiseen
    Create Session    app    http://localhost:5133    verify=False
    ${resp}=          GET On Session    app    /    allow_redirects=${False}    expected_status=302
    Dictionary Should Contain Key    ${resp.headers}    Location