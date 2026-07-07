# Resource 17

resource "aws_instance" "resource_17" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-17"
  }
}
