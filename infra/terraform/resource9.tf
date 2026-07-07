# Resource 9

resource "aws_instance" "resource_9" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-9"
  }
}
