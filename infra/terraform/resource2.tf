# Resource 2

resource "aws_instance" "resource_2" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-2"
  }
}
