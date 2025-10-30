Non Technical Requirements:
---------------------------
- You should provide a README with your solution it should:
- Include information about how to setup and run your solution locally

-- Just Open Solution ParkApi.sln and hit F5 key
-- to open will open swagger page where you can test api
-- you can also run tests for BusinessLogic project (test project name : BusinessLogic.Test)

- Detail any assumptions you made

-- I used in-memory db
-- I populated db with 100 empty park slots
-- not adding repository classes, to provide simple solution (not needed here) just business logic to calculate charge fee
-- not adding resarouces file to store strings (so error messages are hard-coded)

- You could include any questions you would’ve asked had you needed to

-- should it be thread safe solution
-- should we care about optimistic concurency
-- should we sholuld we add appsetting.config file - to predefine how many park slots we have
