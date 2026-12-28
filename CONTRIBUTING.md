# Team workflow
Claim one IO issue and link prerequisites. Branch from main as `feature/IO-03-invoice-ui`.
Use commits such as `feat(web): add invoice list (IO-03)`. Open a PR with test results and ask one teammate to reproduce the change before merging. Keep CI green.
Update the contract and fixtures together. Use synthetic data only. Keep secrets, local uploads and Terraform state out of Git.
